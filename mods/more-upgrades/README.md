# More Upgrades (compatibility rebuild)

Compatibility rebuild of the deprecated PlateUp! Workshop mod **More Upgrades**
(Workshop item `2925086477`).

The original binary is used only as a behavioural reference. This rebuild uses
the current KitchenLib and PreferenceSystem APIs and preserves the original
upgrade-cycle options.

Version 2.3.0 uses one compact option and one grey explanation per upgrade
group. Ambiguous `On`, `Off`, and `Cycle upgrades` states have explicit actions,
while the explanations name the appliances and cycle order without redundant
blue headings. The Preference System manager is also registered only once, so
More Upgrades has a single entry in the mod menu.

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
