# DualWieldBlockPower

BepInEx plugin for Valheim. Companion to Dual Wield: two dual-wielded weapons add their block power together, scaled by a configurable percentage. See `package/README.md` for details.

## Build
Needs Valheim and a BepInEx install with Jotunn (a Gale/r2modman profile works) for reference assemblies, and a C# compiler (Visual Studio Build Tools Roslyn `csc.exe`).

```powershell
./build.ps1                 # builds dist/DualWieldBlockPower.dll
./build.ps1 -Package        # also builds dist/Scooby_Drew902-DualWieldBlockPower-<version>.zip (Thunderstore layout)
./build.ps1 -ValheimDir 'D:\Steam\steamapps\common\Valheim' -BepInExDir '<profile>\BepInEx'
```

## Layout
- `src/DualWieldBlockPower.cs` - the whole plugin
- `package/` - manifest.json, README.md, CHANGELOG.md, icon.png for publishing
- `build.ps1` - build + package script

Plugin ID: `scooby_drew902.valheim.dualwieldblockpower`.

## License
GPL-3.0. See `LICENSE`.
