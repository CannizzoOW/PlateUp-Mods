# More Upgrades (compatibility rebuild)

Compatibility rebuild of the deprecated PlateUp! Workshop mod **More Upgrades**
(Workshop item `2925086477`).

The original binary is used only as a behavioural reference. This rebuild uses
the current KitchenLib and PreferenceSystem APIs and preserves the original
upgrade-cycle options.

Version 2.5.0 uses one compact option and one grey explanation per upgrade
group. A single blue heading clearly separates and names each appliance group,
without repeating the same group as a second blue footnote. Ambiguous `On`,
`Off`, and `Cycle upgrades` states have explicit actions. The Preference System
manager is registered only once, so More Upgrades has a single menu entry. The
seven appliance groups are split across two balanced pages so every option,
description, and navigation control remains inside the visible menu frame.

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
