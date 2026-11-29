# Streamer.bot setup

Cannizzo Chaos Bridge starts with PlateUp and exposes a local API at
`http://127.0.0.1:43384`.

## Native Fetch URL action

Create an Action for the Twitch event, then add **Core > Network > Fetch URL**.
Use one of the following URLs and enable **Parse result as JSON**:

```text
http://127.0.0.1:43384/trigger/add_money?viewer=%userName%&quantity=1
http://127.0.0.1:43384/trigger/remove_money?viewer=%userName%&quantity=1
http://127.0.0.1:43384/trigger/speed_up_players?viewer=%userName%&duration=15
http://127.0.0.1:43384/trigger/slow_players?viewer=%userName%&duration=15
http://127.0.0.1:43384/trigger/restore_patience?viewer=%userName%&quantity=1
http://127.0.0.1:43384/trigger/drain_patience?viewer=%userName%&quantity=1
```

Use a result variable such as `chaos`. The returned JSON includes:

- `status`: `success`, `retry`, or `failed`
- `message`: a human-readable result
- `requestId`: the unique request identifier
- `effect`: the effect ID
- `viewer`: the supplied viewer name
- `gameState`: the PlateUp state that handled the request

`retry` means the request was valid but the current game state could not accept
it, for example because no restaurant run is active or no customers are
waiting. `failed` means the request or effect ID was invalid.

## Useful diagnostic URLs

```text
http://127.0.0.1:43384/health
http://127.0.0.1:43384/effects
http://127.0.0.1:43384/state
```

The first URL confirms whether JavaScript is running and whether the PlateUp
adapter is connected. The effect catalog and state endpoints make it possible
to build a future overlay without putting extra UI inside PlateUp.

## Timed effect controls

```text
http://127.0.0.1:43384/stop/slow_players
http://127.0.0.1:43384/stop/speed_up_players
http://127.0.0.1:43384/stop-all
```

All endpoints are bound to localhost and cannot be called directly from a
remote viewer or another computer on the network.

## WebSocket stream

An overlay or a persistent Streamer.bot WebSocket client can connect to:

```text
ws://127.0.0.1:43384/ws
```

It receives `hello`, `state`, `effect-queued`, and `effect-result` messages.
It can also send commands directly:

```json
{"type":"trigger","effect":"drain_patience","viewer":"ViewerName","quantity":1}
```

```json
{"type":"stop","effect":"slow_players","viewer":"ViewerName"}
```

```json
{"type":"stop-all","viewer":"Broadcaster"}
```
