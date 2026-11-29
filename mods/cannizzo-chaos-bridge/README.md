# Cannizzo Chaos Bridge

Local Streamer.bot pilot bridge for PlateUp!, designed so its effect IDs and
execution layer can later be reused by a Crowd Control game pack.

The public bridge is written in dependency-free JavaScript and runs on Node.js.
A small C# game adapter performs the actual PlateUp changes on Unity's main
thread. Both services listen only on `127.0.0.1`, so they are not exposed to
the local network or internet.

PlateUp starts `bridge/server.js` automatically when the mod loads. Node.js 18
or newer must be installed for the pilot build.

## API

- `GET /health` - bridge and game readiness
- `GET /effects` - effect catalog
- `GET /state` - current PlateUp state
- `GET /trigger/{effect}` - Streamer.bot-friendly effect trigger
- `POST /effects/{effect}` - structured JSON effect trigger
- `GET|POST /stop/{effect}` - stop a timed effect
- `POST /effects/{effect}/stop` - structured stop request
- `GET|POST /stop-all` - stop all timed effects
- `WS /ws` - live state, queue, and effect-result stream

GET example:

```text
http://127.0.0.1:43384/trigger/add_money?viewer=%userName%&quantity=1
```

POST example:

```json
{
  "requestId": "optional-id",
  "viewer": "ViewerName",
  "duration": 15,
  "quantity": 1
}
```

Responses use `success`, `retry`, or `failed` states. JavaScript serialises
effect requests before the C# adapter queues them onto PlateUp's main thread.

## Pilot effects

- `add_money`
- `remove_money`
- `speed_up_players`
- `slow_players`
- `restore_patience`
- `drain_patience`

Timed movement effects are mutually exclusive in this pilot build. Durations
are clamped to 1-180 seconds and quantities to 1-100.

## Streamer.bot

The built-in **Fetch URL** sub-action can call the GET trigger route. Enable
**Parse result as JSON** to expose fields such as `%chaos.status%` and
`%chaos.message%` when the result variable is named `chaos`.

For POST requests, use Streamer.bot's cURL utility or a C# sub-action.

## WebSocket

Connect an overlay or automation client to:

```text
ws://127.0.0.1:43384/ws
```

The server immediately sends `hello` and `state` messages, then broadcasts
changed game state, `effect-queued`, and `effect-result` events. Clients can
send JSON messages with the types `ping`, `state`, `trigger`, `stop`, and
`stop-all`. For example:

```json
{"type":"trigger","effect":"slow_players","viewer":"ViewerName","duration":15}
```

## Logs

- JavaScript startup and effect results are relayed to PlateUp's `Player.log`.
- JavaScript request history is stored as JSON Lines in
  `%LOCALAPPDATA%\CannizzoChaosBridge\bridge-events.jsonl`.
- Executed game effects are also stored in PlateUp's persistent data folder at
  `CannizzoChaosBridge\pilot-events.jsonl`.

## Dependencies

- KitchenLib
- HarmonyX (through the normal PlateUp mod stack)
- Node.js 18 or newer (pilot build only)
