# ModAtlas

[简体中文](README.md) | **English**

[![.NET 11](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Avalonia 12](https://img.shields.io/badge/Avalonia-12-8B44AC)](https://avaloniaui.net/)
[![License: MIT](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

**A cross-version mod comparison desktop client for Minecraft.**

ModAtlas is for players who keep several Minecraft instances: add a directory and scan it for instances, pick any instance as the reference, see which mods are missing from the others, use a global ignore list and user-defined equivalence groups to find candidate replacements, and optionally look up or download mods by explicit mod id from Modrinth and CurseForge for the target game version and Fabric or NeoForge loader.

> **Status: project skeleton + Core contracts.** The repository contains the .NET 11 / Avalonia 12 solution, dependency injection, configuration, theming, file logging, unhandled-exception logging and a global Toast notification layer. The Core layer defines models and interface contracts for instances, mods, rules and substitution sets, but their implementations are not done yet; instance discovery, mod scanning, gap comparison, the ignore list, substitution groups, online lookup and missing-mod downloads are not implemented yet. The main window currently only hosts the Toast layer and has no product content.

Documentation (Chinese): [Docs index](docs/README.md) · [Product notes](docs/product.md) · [Architecture](docs/architecture.md)

## Planned capabilities

- Add a directory by hand and scan it to discover instances; a directory counts as an instance only when it has a `mods` subdirectory and its Minecraft version, loader identity and loader version can be read. The first version reads only version JSON metadata inside the instance directory; a launcher root such as `.minecraft` itself is not an instance; only instance folder paths are recorded. No fixed `.minecraft/versions` layout is required. Discovered instance records are persisted automatically and loaded at startup; instance names can be changed and persisted through the instance manager, and records whose folders are missing are kept with a prompt so the user can remove them.
- Read only each instance's own `<instance directory>/mods`; `mods` directories in other locations are not read or merged.
- The first version supports Fabric and NeoForge: read only the loader metadata of top-level JARs in each instance's `mods` directory (Fabric `fabric.mod.json`, NeoForge `mods.toml` / `neoforge.mods.toml`) for the mod id and name; versions are not read, nested JARs are not scanned and local dependencies are not parsed. A failed JAR does not abort the scan. Other loaders (such as Forge and Quilt) are recognised as unsupported and excluded.
- Pick any instance as the reference and compare gaps by mod id (ignoring version differences); results distinguish missing mods and already-substituted items. No feature-mod/library classification is performed, and embedded items are not recognised.
- Global ignore list: maintained manually by mod id and persisted automatically; ignored mod ids are filtered on both sides of comparisons and in substitute checks, candidate substitutions and downloads.
- User-defined, named and automatically persisted global substitution groups: different groups may overlap on the same mod id; when an id is missing, the union of other members from all groups containing it is shown as candidate replacements, excluding ignored ids.
- Optionally look up explicit mod ids (gap items or candidate replacement items) on Modrinth and CurseForge for the target game version and loader (Fabric or NeoForge), recording the source, lookup time and release channel.
- Online lookup and downloads prefer Modrinth and fall back to CurseForge when no build is available.
- CurseForge uses the user's own API Key: paste it on the settings page (validated on the first lookup) or provide it through an environment variable. Keys saved from the settings page are protected with OS credentials (Windows DPAPI, macOS Keychain, Linux keyring); CurseForge is unavailable without a Key.
- Missing-mod downloads: check gap items, download a selected candidate replacement, or download all gaps in one click; the app automatically picks the latest build matching the target version and loader and recursively resolves required dependencies from online build metadata (already directly installed top-level mods and ignored dependencies are excluded), then writes the files into the target instance's `<instance directory>/mods` after user confirmation. All release channels are included by default.
- Target platforms for the first version: Windows, Linux and macOS.

## What is in place

- Three production projects (`App`, `Core`, `Infrastructure`) and two test projects; dependencies flow `App → Infrastructure → Core`.
- `Program` is the composition root: it loads JSON configuration from `Settings`, registers dependency injection and wires up file logging.
- `AppSettings.json` persists the theme mode (System, Light, Dark) and Toast options (position, maximum count, duration); `LogSettings.json` persists log options. Neither has a settings UI yet.
- A global Toast layer shows transient toasts with a progress bar, configurable position, maximum count and duration, pauses on hover, and runs a click callback before closing. Unhandled UI-thread exceptions and unobserved task exceptions are surfaced through Toast notifications.
- The theme mode is applied to the application theme at startup.
- File logs go to `Logs/Latest.log`, which is rotated to a timestamped file at startup when it already has content; unhandled exceptions go to `UnhandledException.txt` and are surfaced through Toast notifications with their message and log path.
- The Core layer defines models such as `ModId`, `ModEntry` and `GameInstance` plus the `IGameInstanceManager`, `IModLoader`, `IModRules` and `ISubstitutionSet` contracts; implementations and DI registration are still to be done in Infrastructure.

## Technology

- .NET 11 (`net11.0`); the SDK is pinned by `global.json` to 11.0.100 with `latestFeature` roll-forward and prereleases disallowed.
- Avalonia 12.2.2, Fluent theme, CommunityToolkit.Mvvm 8.4.2.
- Microsoft.Extensions.DependencyInjection / Logging / Configuration.Json 11.0.1.
- xUnit v3 4.0.4 and Moq 4.21.0 with Microsoft Testing Platform.
- Downloader 7.1.1 (referenced by `ModAtlas.Infrastructure`, not used yet).
- Central package management through `Directory.Packages.props`.

## Solution layout

```text
ModAtlas.slnx
├── src/
│   ├── ModAtlas.App            Avalonia desktop client and composition root
│   ├── ModAtlas.Core           domain models and interface contracts (no implementations yet)
│   └── ModAtlas.Infrastructure data directories, file logging, unhandled-exception handling and pending Core implementations
├── tests/
│   ├── ModAtlas.Core.Tests
│   └── ModAtlas.Infrastructure.Tests
└── docs/
    ├── product.md              product notes
    └── architecture.md         architecture notes
```

Dependencies flow `App → Infrastructure → Core`, and each test project references its corresponding production project. Core models and interface contracts exist, but there are no business implementations or use cases yet.

## Getting started

Requires the .NET 11 SDK. `global.json` specifies the SDK version and test runner.

```powershell
dotnet restore ModAtlas.slnx
dotnet build ModAtlas.slnx
dotnet run --project src/ModAtlas.App/ModAtlas.App.csproj
```

Tests:

```powershell
dotnet test ModAtlas.slnx
```

Only two smoke tests exist at the moment; product functionality is not implemented yet. The target platforms for the first version are Windows, Linux and macOS. The project files declare `win-x64`, `linux-x64` and `osx-x64` runtime identifiers; actual platform support still needs release verification.

## Data directory

The data directory is created on first use. Its default location comes from `Environment.SpecialFolder.ApplicationData` (normally `%APPDATA%\ModAtlas` on Windows) and can be overridden with the `ModAtlas_Data_Root_Dir` environment variable.

```text
ModAtlas/
├── Datas/        # reserved for instance records, mod rules and other business data (not implemented yet)
├── Logs/         # Latest.log and time-rotated logs
├── Settings/     # AppSettings.json, LogSettings.json
└── UnhandledException.txt
```

The two JSON files under `Settings` are written when the corresponding option changes, and `UnhandledException.txt` is only generated when an unhandled exception is caught. Logs keep at most five log files, including `Latest.log`, by default and use `Information` as the minimum level. See the [architecture notes](docs/architecture.md) for implementation details.

## Scope

The first version does not include: other loaders such as Forge or Quilt (recognised as unsupported and excluded); mod type identification or automatic classification; JAR-in-JAR embedded mod scanning or already-embedded item detection; local JAR dependency metadata parsing; instance metadata from other launchers; arbitrary mod id online search; instance launch; or modpack import/export. Core analysis works offline; online lookup and missing-mod downloads are optional enhancements, and CurseForge requires the user's own API Key.

## License

[MIT](LICENSE) © 2026 xiting910
