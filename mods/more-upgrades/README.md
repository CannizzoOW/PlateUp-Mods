# More Upgrades (compatibility rebuild)

Compatibility rebuild of the deprecated PlateUp! Workshop mod **More Upgrades**
(Workshop item `2925086477`).

The original binary is used only as a behavioural reference. This rebuild uses
the current KitchenLib and PreferenceSystem APIs and preserves the original
upgrade-cycle options.

Version 2.2.0 replaces ambiguous `On`, `Off`, and `Cycle upgrades` states with
explicit actions. Every setting names the affected appliances and explains the
exact order used by cycle mode.

## Build

The project defaults to the standard Steam paths on Windows. Override `GameDir`
and `WorkshopDir` as MSBuild properties if Steam is installed elsewhere.

```powershell
dotnet build -c Release
```

## Install

Subscribe to KitchenLib and PreferenceSystem, then put the resulting
`MoreUpgrades.dll` in a local PlateUp mod directory. Unsubscribe from deprecated
Workshop item `2925086477`; loading both copies creates duplicate preference
menus because both use the same mod ID.
