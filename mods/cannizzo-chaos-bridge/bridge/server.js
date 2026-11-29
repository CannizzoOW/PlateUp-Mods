'use strict';

const http = require('node:http');
const net = require('node:net');
const fs = require('node:fs');
const os = require('node:os');
const path = require('node:path');
const { createHash, randomUUID } = require('node:crypto');

const HOST = '127.0.0.1';
const HTTP_PORT = numberFromEnv('CANNIZZO_CHAOS_HTTP_PORT', 43384);
const ADAPTER_PORT = numberFromEnv('CANNIZZO_CHAOS_ADAPTER_PORT', 43385);
const PARENT_PID = numberFromEnv('CANNIZZO_CHAOS_PARENT_PID', 0);
const MAX_BODY_BYTES = 32 * 1024;
const MAX_PENDING_EFFECTS = 64;
const ADAPTER_TIMEOUT_MS = 5000;
const WEBSOCKET_GUID = '258EAFA5-E914-47DA-95CA-C5AB0DC85B11';

const effects = Object.freeze([
  { id: 'add_money', name: 'Add Money', category: 'Money', description: 'Adds 10 coins per quantity.', supportsQuantity: true },
  { id: 'remove_money', name: 'Remove Money', category: 'Money', description: 'Removes 10 coins per quantity without going below zero.', supportsQuantity: true },
  { id: 'speed_up_players', name: 'Speed Up Players', category: 'Players', description: 'Increases all player movement speed temporarily.', defaultDuration: 15 },
  { id: 'slow_players', name: 'Slow Players', category: 'Players', description: 'Reduces all player movement speed temporarily.', defaultDuration: 15 },
  { id: 'restore_patience', name: 'Restore Patience', category: 'Customers', description: 'Restores 10 seconds of active customer patience per quantity.', supportsQuantity: true },
  { id: 'drain_patience', name: 'Drain Patience', category: 'Customers', description: 'Removes 5 seconds of active customer patience per quantity.', supportsQuantity: true }
]);

const effectById = new Map(effects.map((effect) => [effect.id, effect]));
const logDirectory = path.join(process.env.LOCALAPPDATA || os.homedir(), 'CannizzoChaosBridge');
const eventLog = path.join(logDirectory, 'bridge-events.jsonl');
let effectQueue = Promise.resolve();
let pendingEffects = 0;
const websocketClients = new Set();
let lastBroadcastState = '';

fs.mkdirSync(logDirectory, { recursive: true });

const server = http.createServer(async (request, response) => {
  setCommonHeaders(response);

  if (request.method === 'OPTIONS') {
    response.writeHead(204);
    response.end();
    return;
  }

  try {
    const url = new URL(request.url, `http://${HOST}:${HTTP_PORT}`);
    const route = url.pathname.replace(/\/+$/, '') || '/';

    if (request.method === 'GET' && route === '/health') {
      const state = await tryAdapterState();
      sendJson(response, 200, {
        status: 'ok',
        service: 'Cannizzo Chaos Bridge',
        version: '0.2.0',
        runtime: `Node.js ${process.version}`,
        gameConnected: state.status !== 'offline',
        gameState: state.gameState || 'unknown',
        pendingEffects
      });
      return;
    }

    if (request.method === 'GET' && route === '/effects') {
      sendJson(response, 200, { status: 'ok', effects });
      return;
    }

    if (request.method === 'GET' && route === '/state') {
      const state = await tryAdapterState();
      sendJson(response, state.status === 'offline' ? 503 : 200, state);
      return;
    }

    if ((request.method === 'GET' || request.method === 'POST') && route === '/stop-all') {
      const payload = await readPayload(request, url);
      const result = await enqueueEffect({ type: 'stop-all', ...payload });
      sendEffectResult(response, result);
      return;
    }

    const triggerMatch = route.match(/^\/trigger\/([a-z0-9_-]+)$/i);
    if (request.method === 'GET' && triggerMatch) {
      const result = await triggerEffect(triggerMatch[1], await readPayload(request, url));
      sendEffectResult(response, result);
      return;
    }

    const effectMatch = route.match(/^\/effects\/([a-z0-9_-]+)$/i);
    if (request.method === 'POST' && effectMatch) {
      const result = await triggerEffect(effectMatch[1], await readPayload(request, url));
      sendEffectResult(response, result);
      return;
    }

    const stopMatch = route.match(/^\/stop\/([a-z0-9_-]+)$/i) || route.match(/^\/effects\/([a-z0-9_-]+)\/stop$/i);
    if ((request.method === 'GET' || request.method === 'POST') && stopMatch) {
      const payload = await readPayload(request, url);
      const result = await enqueueEffect({ type: 'stop', effect: stopMatch[1], ...payload });
      sendEffectResult(response, result);
      return;
    }

    sendJson(response, 404, { status: 'failed', message: 'Endpoint not found.' });
  } catch (error) {
    logEvent('request-error', { method: request.method, url: request.url, error: error.message });
    sendJson(response, error.statusCode || 500, { status: 'failed', message: error.message });
  }
});

server.listen(HTTP_PORT, HOST, () => {
  console.log(`HTTP API ready at http://${HOST}:${HTTP_PORT}`);
  console.log(`Game adapter target is ${HOST}:${ADAPTER_PORT}`);
  logEvent('bridge-started', { httpPort: HTTP_PORT, adapterPort: ADAPTER_PORT, parentPid: PARENT_PID });
});

server.on('upgrade', (request, socket, head) => {
  let route;
  try {
    route = new URL(request.url, `http://${HOST}:${HTTP_PORT}`).pathname;
  } catch {
    rejectUpgrade(socket, 400, 'Bad Request');
    return;
  }

  if (route !== '/ws') {
    rejectUpgrade(socket, 404, 'Not Found');
    return;
  }

  const key = request.headers['sec-websocket-key'];
  const version = request.headers['sec-websocket-version'];
  const upgrade = String(request.headers.upgrade || '').toLowerCase();
  if (!key || version !== '13' || upgrade !== 'websocket') {
    rejectUpgrade(socket, 400, 'Bad Request');
    return;
  }

  const accept = createHash('sha1').update(`${key}${WEBSOCKET_GUID}`).digest('base64');
  socket.write([
    'HTTP/1.1 101 Switching Protocols',
    'Upgrade: websocket',
    'Connection: Upgrade',
    `Sec-WebSocket-Accept: ${accept}`,
    '',
    ''
  ].join('\r\n'));

  const client = {
    id: randomUUID(),
    socket,
    buffer: head && head.length ? Buffer.from(head) : Buffer.alloc(0)
  };
  websocketClients.add(client);
  socket.setNoDelay(true);
  socket.on('data', (chunk) => receiveWebSocketData(client, chunk));
  socket.on('close', () => websocketClients.delete(client));
  socket.on('error', () => websocketClients.delete(client));

  sendWebSocket(client, {
    type: 'hello',
    service: 'Cannizzo Chaos Bridge',
    version: '0.2.0',
    clientId: client.id,
    effects
  });
  void sendCurrentState(client);
  if (client.buffer.length) receiveWebSocketData(client, Buffer.alloc(0));
});

server.on('error', (error) => {
  console.error(`HTTP server error: ${error.message}`);
  logEvent('bridge-error', { error: error.message, code: error.code });
  process.exitCode = 1;
});

if (PARENT_PID > 0) {
  const parentMonitor = setInterval(() => {
    try {
      process.kill(PARENT_PID, 0);
    } catch {
      clearInterval(parentMonitor);
      logEvent('plateup-exited', { parentPid: PARENT_PID });
      server.close(() => process.exit(0));
    }
  }, 2000);
  parentMonitor.unref();
}

const stateBroadcastTimer = setInterval(async () => {
  if (!websocketClients.size) return;
  const state = await tryAdapterState();
  const serialized = JSON.stringify(state);
  if (serialized === lastBroadcastState) return;
  lastBroadcastState = serialized;
  broadcastWebSocket({ type: 'state', ...state });
}, 1000);
stateBroadcastTimer.unref();

async function triggerEffect(effectId, payload) {
  const effect = effectById.get(effectId);
  if (!effect) {
    return { status: 'failed', message: `Unknown effect ID: ${effectId}` };
  }

  return enqueueEffect({
    type: 'trigger',
    effect: effect.id,
    requestId: cleanText(payload.requestId, randomUUID(), 128),
    viewer: cleanText(payload.viewer, 'anonymous', 128),
    duration: clampInteger(payload.duration, effect.defaultDuration || 0, 0, 180),
    quantity: clampInteger(payload.quantity, 1, 1, 100)
  });
}

function enqueueEffect(command) {
  if (pendingEffects >= MAX_PENDING_EFFECTS) {
    return Promise.resolve({ status: 'retry', message: 'The JavaScript effect queue is full.' });
  }

  pendingEffects += 1;
  broadcastWebSocket({
    type: 'effect-queued',
    requestId: command.requestId,
    effect: command.effect || null,
    viewer: command.viewer || 'anonymous',
    pendingEffects
  });
  const run = effectQueue.then(() => callAdapter(command));
  effectQueue = run.catch(() => undefined);

  return run
    .then((result) => {
      logEvent('effect-result', { command, result });
      console.log(`${String(result.status).toUpperCase()} effect=${command.effect || 'all'} viewer=${command.viewer || 'anonymous'} message=${result.message}`);
      broadcastWebSocket({ type: 'effect-result', ...result });
      return result;
    })
    .catch((error) => {
      const result = { status: 'retry', message: 'PlateUp is not connected to the JavaScript bridge.', error: error.message };
      logEvent('effect-result', { command, result });
      broadcastWebSocket({
        type: 'effect-result',
        requestId: command.requestId,
        effect: command.effect || null,
        viewer: command.viewer || 'anonymous',
        ...result
      });
      return result;
    })
    .finally(() => {
      pendingEffects -= 1;
    });
}

async function handleWebSocketMessage(client, payload) {
  let message;
  try {
    message = JSON.parse(payload.toString('utf8'));
  } catch {
    sendWebSocket(client, { type: 'error', status: 'failed', message: 'WebSocket messages must be valid JSON.' });
    return;
  }

  try {
    switch (message.type) {
      case 'ping':
        sendWebSocket(client, { type: 'pong', timestampUtc: new Date().toISOString() });
        break;
      case 'state':
        await sendCurrentState(client);
        break;
      case 'trigger':
        await triggerEffect(String(message.effect || ''), message);
        break;
      case 'stop':
        await enqueueEffect({
          type: 'stop',
          effect: cleanText(message.effect, '', 128),
          requestId: cleanText(message.requestId, randomUUID(), 128),
          viewer: cleanText(message.viewer, 'anonymous', 128)
        });
        break;
      case 'stop-all':
        await enqueueEffect({
          type: 'stop-all',
          requestId: cleanText(message.requestId, randomUUID(), 128),
          viewer: cleanText(message.viewer, 'anonymous', 128)
        });
        break;
      default:
        sendWebSocket(client, { type: 'error', status: 'failed', message: 'Unknown WebSocket message type.' });
        break;
    }
  } catch (error) {
    sendWebSocket(client, { type: 'error', status: 'failed', message: error.message });
  }
}

async function sendCurrentState(client) {
  const state = await tryAdapterState();
  sendWebSocket(client, { type: 'state', ...state });
}

function receiveWebSocketData(client, chunk) {
  client.buffer = Buffer.concat([client.buffer, chunk]);

  while (client.buffer.length >= 2) {
    const first = client.buffer[0];
    const second = client.buffer[1];
    const isFinal = (first & 0x80) !== 0;
    const opcode = first & 0x0f;
    const isMasked = (second & 0x80) !== 0;
    let length = second & 0x7f;
    let offset = 2;

    if (length === 126) {
      if (client.buffer.length < 4) return;
      length = client.buffer.readUInt16BE(2);
      offset = 4;
    } else if (length === 127) {
      if (client.buffer.length < 10) return;
      const high = client.buffer.readUInt32BE(2);
      if (high !== 0) {
        closeWebSocket(client, 1009, 'Message too large');
        return;
      }
      length = client.buffer.readUInt32BE(6);
      offset = 10;
    }

    if (!isMasked) {
      closeWebSocket(client, 1002, 'Client frames must be masked');
      return;
    }
    if (length > MAX_BODY_BYTES) {
      closeWebSocket(client, 1009, 'Message too large');
      return;
    }
    if (client.buffer.length < offset + 4 + length) return;

    const mask = client.buffer.subarray(offset, offset + 4);
    offset += 4;
    const payload = Buffer.from(client.buffer.subarray(offset, offset + length));
    client.buffer = client.buffer.subarray(offset + length);
    for (let index = 0; index < payload.length; index += 1) {
      payload[index] ^= mask[index % 4];
    }

    if (!isFinal) {
      closeWebSocket(client, 1003, 'Fragmented messages are not supported');
      return;
    }
    if (opcode === 0x8) {
      closeWebSocket(client, 1000, 'Goodbye');
      return;
    }
    if (opcode === 0x9) {
      sendWebSocketFrame(client.socket, 0xA, payload);
      continue;
    }
    if (opcode === 0xA) continue;
    if (opcode !== 0x1) {
      closeWebSocket(client, 1003, 'Only JSON text messages are supported');
      return;
    }

    void handleWebSocketMessage(client, payload);
  }
}

function sendWebSocket(client, value) {
  if (!client || client.socket.destroyed) return;
  sendWebSocketFrame(client.socket, 0x1, Buffer.from(JSON.stringify(value), 'utf8'));
}

function broadcastWebSocket(value) {
  for (const client of websocketClients) sendWebSocket(client, value);
}

function sendWebSocketFrame(socket, opcode, payload) {
  if (socket.destroyed) return;
  let header;
  if (payload.length < 126) {
    header = Buffer.from([0x80 | opcode, payload.length]);
  } else if (payload.length <= 0xffff) {
    header = Buffer.allocUnsafe(4);
    header[0] = 0x80 | opcode;
    header[1] = 126;
    header.writeUInt16BE(payload.length, 2);
  } else {
    header = Buffer.allocUnsafe(10);
    header[0] = 0x80 | opcode;
    header[1] = 127;
    header.writeUInt32BE(0, 2);
    header.writeUInt32BE(payload.length, 6);
  }
  socket.write(Buffer.concat([header, payload]));
}

function closeWebSocket(client, code, reason) {
  if (!client || client.socket.destroyed) return;
  const reasonBuffer = Buffer.from(reason || '', 'utf8').subarray(0, 123);
  const payload = Buffer.allocUnsafe(2 + reasonBuffer.length);
  payload.writeUInt16BE(code, 0);
  reasonBuffer.copy(payload, 2);
  sendWebSocketFrame(client.socket, 0x8, payload);
  client.socket.end();
  websocketClients.delete(client);
}

function rejectUpgrade(socket, statusCode, statusText) {
  socket.end(`HTTP/1.1 ${statusCode} ${statusText}\r\nConnection: close\r\n\r\n`);
}

function callAdapter(command) {
  return new Promise((resolve, reject) => {
    const socket = net.createConnection({ host: HOST, port: ADAPTER_PORT });
    let buffer = '';
    let settled = false;

    const finish = (error, result) => {
      if (settled) return;
      settled = true;
      socket.destroy();
      error ? reject(error) : resolve(result);
    };

    socket.setTimeout(ADAPTER_TIMEOUT_MS);
    socket.on('connect', () => socket.write(`${JSON.stringify(command)}\n`));
    socket.on('data', (chunk) => {
      buffer += chunk.toString('utf8');
      const newline = buffer.indexOf('\n');
      if (newline < 0) return;
      try {
        finish(null, JSON.parse(buffer.slice(0, newline)));
      } catch (error) {
        finish(new Error(`Adapter returned invalid JSON: ${error.message}`));
      }
    });
    socket.on('timeout', () => finish(new Error('Game adapter timed out.')));
    socket.on('error', (error) => finish(error));
    socket.on('end', () => {
      if (!settled) finish(new Error('Game adapter disconnected before replying.'));
    });
  });
}

async function tryAdapterState() {
  try {
    return await callAdapter({ type: 'state' });
  } catch (error) {
    return { status: 'offline', gameState: 'unknown', acceptingEffects: false, message: error.message };
  }
}

async function readPayload(request, url) {
  const queryPayload = Object.fromEntries(url.searchParams.entries());
  if (request.method === 'GET') return queryPayload;

  let body = '';
  for await (const chunk of request) {
    body += chunk.toString('utf8');
    if (Buffer.byteLength(body, 'utf8') > MAX_BODY_BYTES) {
      const error = new Error('Request body is too large.');
      error.statusCode = 413;
      throw error;
    }
  }

  if (!body.trim()) return queryPayload;
  try {
    return { ...queryPayload, ...JSON.parse(body) };
  } catch {
    const error = new Error('Request body must be valid JSON.');
    error.statusCode = 400;
    throw error;
  }
}

function sendEffectResult(response, result) {
  const statusCode = result.status === 'success' ? 200 : result.status === 'retry' ? 409 : 400;
  sendJson(response, statusCode, result);
}

function sendJson(response, statusCode, value) {
  const body = JSON.stringify(value, null, 2);
  response.writeHead(statusCode, {
    'Content-Type': 'application/json; charset=utf-8',
    'Content-Length': Buffer.byteLength(body)
  });
  response.end(body);
}

function setCommonHeaders(response) {
  response.setHeader('Access-Control-Allow-Origin', '*');
  response.setHeader('Access-Control-Allow-Headers', 'Content-Type');
  response.setHeader('Access-Control-Allow-Methods', 'GET, POST, OPTIONS');
  response.setHeader('Cache-Control', 'no-store');
}

function logEvent(type, data) {
  const line = JSON.stringify({ timestampUtc: new Date().toISOString(), type, ...data });
  fs.appendFile(eventLog, `${line}\n`, (error) => {
    if (error) console.error(`Could not write bridge log: ${error.message}`);
  });
}

function cleanText(value, fallback, maxLength) {
  const text = String(value ?? '').trim();
  return (text || fallback).slice(0, maxLength);
}

function clampInteger(value, fallback, minimum, maximum) {
  const parsed = Number.parseInt(value, 10);
  return Math.min(maximum, Math.max(minimum, Number.isFinite(parsed) ? parsed : fallback));
}

function numberFromEnv(name, fallback) {
  const parsed = Number.parseInt(process.env[name], 10);
  return Number.isFinite(parsed) ? parsed : fallback;
}
