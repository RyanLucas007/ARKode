# ARKode – Spawn code path correction (November 2026)

## Root cause

Before this correction, `BlueprintPathBuilder` always produced `/Game/Mods/<ModName>/...` even for ARK: Survival Ascended. ASA mods made through the current UGC plugin workflow normally use `/<PluginName>/...` as the in-game mount point. The physical `Content/` directory inside an ASA plugin must also be removed from generated paths. This mismatch can cause `GiveItem` and `SpawnDino` to fail, while `GMSummon` continues to work because it uses only the short generated class name.

## Changes

- ASE keeps its legacy `/Game/Mods/<ModName>/...` paths.
- ASA uses `/<PluginName>/...`, stripping a leading physical `Content/` folder.
- Detects a plugin name from its `.uplugin` file when present.
- Accepts selecting the ASA plugin root or its `Content` folder.
- Scans ASA `Content/` folder when present.
- Adds `GFI` as an alternative to item `GiveItem` and `Summon` as an alternative to wild `SpawnDino`, while preserving the original commands and `GMSummon`.
- Adds alternatives to the Excel, TXT, CSV exports and the UI preview.
- Invalidates previous scans after quantity, quality, level or Base-filter changes to prevent exporting stale commands.
- Adds path and command regression smoke tests, and a Windows publish script.

## Test the fixed commands in ARK

1. Rebuild/publish the application so it uses the changed code.
2. Enable your actual mod in the game/server before attempting spawn commands.
3. Select the *source plugin root* in ARKode, click Scan, then Generate Files.
4. Verify that an ASA Blueprint Path begins with `/<PluginName>/` and **does not** begin with `/Game/Mods/` or include `/Content/`.
5. Try `GFI` and `Summon` as short-form fallbacks if the full-path commands fail. `Summon` generates a wild creature at a random level; `SpawnDino` lets you specify the level.
6. On a protected dedicated server, first authorize cheats with `enablecheats <admin password>`.
7. For any asset still failing, right-click it in the ASA DevKit Content Browser and use **Copy Reference** to compare the exact runtime path against the generated path. If these differ, the actual Unreal mount point is authoritative.

### Example (ASA)

Physical file:

```
F:\ARKDevkit\Projects\ShooterGame\Mods\MyASAPlugin\Content\Items\PrimalItem_Test.uasset
```

Correct generated command:

```
admincheat GiveItem "Blueprint'/MyASAPlugin/Items/PrimalItem_Test.PrimalItem_Test'" 1 1 0
```

### Example (ASE)

Physical file:

```
F:\ARKEditor\Projects\ShooterGame\Content\Mods\LegacyMod\Items\PrimalItem_Test.uasset
```

Correct generated command:

```
admincheat GiveItem "Blueprint'/Game/Mods/LegacyMod/Items/PrimalItem_Test.PrimalItem_Test'" 1 1 0
```

## Build

Requires Visual Studio 2026/.NET 10 SDK (plus Windows desktop workload for WinForms), and package restore for ClosedXML.

In Windows PowerShell, from the project root:

```powershell
./scripts/Build-Release.ps1
```

This runs the smoke tests and publishes a `win-x64` framework-dependent single-file executable under `release/win-x64`. The target PC needs the **.NET 10 Desktop Runtime** installed.

Manual test command:

```powershell
dotnet run --project ./Tests/ARKode.SmokeTests/ARKode.SmokeTests.csproj -c Release
```

The generated commands are derived from file names/paths; `.uasset` internals are not parsed. Validate them inside the target game. No automated test can guarantee that every asset is registered/spawnable in ARK.
