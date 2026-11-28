# Restart Day - Soft Opening

A current PlateUp! replacement for the deprecated Workshop mod **Restart Day
(Soft Opening)** (`2927047484`).

The host receives a **Restart Day** entry directly above **Continue** in the
restaurant pause menu during an active day. It is hidden during preparation.
Selecting it sends PlateUp's native clean-restart event immediately: there is
no confirmation submenu. The pause menu closes as the restart begins, so it is
not left open after the restaurant reloads.

An optional **Game-over restart offer** is available under Mod Preferences. It
is disabled by default. When enabled, a failed run asks whether to restart the
current day on any day, using a short prompt without the original day-3 limit
message. When disabled, no game-over restart offer is created.

The button is not shown to multiplayer clients.

## Required Workshop items

- HarmonyX (`2898033283`)
- KitchenLib (`2898069883`)
- PreferenceSystem (`2949018507`)

Do not install this alongside another Restart Day mod.
