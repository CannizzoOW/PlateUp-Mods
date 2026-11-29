'use strict';

const http = require('node:http');
const net = require('node:net');
const fs = require('node:fs');
const os = require('node:os');
const path = require('node:path');
const { randomUUID } = require('node:crypto');

const HOST = '127.0.0.1';
const HTTP_PORT = numberFromEnv('CANNIZZO_CHAOS_HTTP_PORT', 43384);
const ADAPTER_PORT = numberFromEnv('CANNIZZO_CHAOS_ADAPTER_PORT', 43385);
const PARENT_PID = numberFromEnv('CANNIZZO_CHAOS_PARENT_PID', 0);
const MAX_BODY_BYTES = 32 * 1024;
const MAX_PENDING_EFFECTS = 64;
const ADAPTER_TIMEOUT_MS = 5000;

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
        version: '0.1.0',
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
  const run = effectQueue.then(() => callAdapter(command));
  effectQueue = run.catch(() => undefined);

  return run
    .then((result) => {
      logEvent('effect-result', { command, result });
      console.log(`${String(result.status).toUpperCase()} effect=${command.effect || 'all'} viewer=${command.viewer || 'anonymous'} message=${result.message}`);
      return result;
    })
    .catch((error) => {
      const result = { status: 'retry', message: 'PlateUp is not connected to the JavaScript bridge.', error: error.message };
      logEvent('effect-result', { command, result });
      return result;
    })
    .finally(() => {
      pendingEffects -= 1;
    });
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
