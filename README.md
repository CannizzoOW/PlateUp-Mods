# Cannizzo PlateUp Mods

Source code and downloadable builds for Cannizzo's PlateUp mods.

## Mods

### Hot Pot House Enhanced

Visual and gameplay-presentation fixes for Hot Pot House, including improved provider displays and one soup bowl per guest when a shared hot pot is served.

Required Workshop items: HarmonyX, KitchenLib, Soups Plus, and Hot Pot House.

### Hot Pot House - CountUp! Compatibility

Lets CountUp! display the remaining number of Hot Pot House side dishes without duplicate labels or counters.

### More Upgrades

A current rebuild of the deprecated More Upgrades mod. Adds configurable research cycles for hobs, counters, tables, mops, combiners, portioners, footwear, and player tools. Each group has a blue appliance heading, an explicit setting, and one concise grey explanation.

Required Workshop items: HarmonyX, KitchenLib, and PreferenceSystem.

### Restart Day - Soft Opening

Adds a host-only Restart Day option directly above Continue during an active day. An optional, default-off preference can also offer a clean current-day restart after a failed run on any day.

Required Workshop items: HarmonyX, KitchenLib, and PreferenceSystem.

### Cannizzo Chaos Bridge (pilot)

A local Streamer.bot bridge for triggering controlled PlateUp effects without adding visual clutter to the game. The public HTTP API, request queue, validation, and event logging are written in JavaScript; a small C# adapter applies approved effects on PlateUp's main thread.

The pilot listens only on `127.0.0.1`, starts and stops with PlateUp, and provides both HTTP triggers and a live WebSocket stream for overlays. It is structured so the same effect IDs can later be reused by a Crowd Control game pack. Node.js 18 or newer is required for the pilot build.

## Installer integration

[`mods.json`](mods.json) is the update manifest used by Cannizzo ModPatcher. Published DLLs are stored in each mod's `dist` directory and protected by SHA-256 checksums in the manifest.

These mods do not redistribute Hot Pot House, CountUp!, Soups Plus, KitchenLib, or HarmonyX.

## Cannizzo ModPatcher

Cannizzo ModPatcher finds PlateUp from Steam even when no `Mods` directory exists, creates it when needed, and retrieves the current mod catalog and verified DLLs from this repository. Its source is available in [`patcher`](patcher/).

![Cannizzo ModPatcher 2.0 interface](patcher/assets/modpatcher-ui-preview.png)

Download the ready-to-run Windows build from the [latest release](https://github.com/CannizzoOW/PlateUp-Mods/releases/latest).
