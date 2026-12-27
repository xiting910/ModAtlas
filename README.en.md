# ModAtlas

[简体中文](README.md) | **English**

[![.NET 11](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Avalonia 12](https://img.shields.io/badge/Avalonia-12-8B44AC)](https://avaloniaui.net/)
[![License: MIT](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

**A cross-version mod comparison desktop client for Minecraft.**

ModAtlas is for players who keep several Minecraft instances: add a directory and scan it for instances, pick any instance as the reference, see which mods are missing from the others, then use user-defined equivalence groups to find candidate replacements, optionally check Modrinth and CurseForge for Fabric builds for the target game version, or download missing mods directly.

> **Status: project skeleton.** The repository contains the .NET 11 / Avalonia 12 solution, dependency injection, configuration, theming, file logging, unhandled-exception logging and a global Toast notification layer. Instance discovery, mod scanning, version comparison, equivalence groups, online lookup and missing-mod downloads are not implemented yet. The main window currently only hosts the Toast layer and has no product content.

Documentation (Chinese): [Docs index](docs/README.md) · [Product notes](docs/product.md) · [Architecture](docs/architecture.md)

## Planned capabilities

- Add a directory by hand and scan it to discover instances; no fixed `.minecraft/versions` layout is required.
- Read only each instance's own `<instance directory>/mods`; `mods` directories in other locations are not read or merged.
- The first version supports Fabric only: read `id`, `version`, `depends` and related metadata from `fabric.mod.json` inside each mod JAR, and recognise JAR-in-JAR embedded mods.
- Pick any instance as the reference and compare missing mods by mod id (ignoring version differences); classify feature mods, libraries and already embedded mods, with automatic results editable by the user.
- User-defined, persisted equivalence groups: group mod ids that can stand in for each other across versions, and show the other group members as candidate replacements when an id is missing.
- Optionally look up missing mods for the target game version and Fabric loader on Modrinth and CurseForge, recording the source, lookup time and release channel.
- Online lookup and downloads prefer Modrinth and fall back to CurseForge when no build is available.
- CurseForge uses the user's own API Key: paste it on the settings page (validated on the first lookup) or provide it through an environment variable. Keys saved from the settings page are protected with OS credentials (Windows DPAPI, macOS Keychain, Linux keyring); CurseForge is unavailable without a Key.
- Missing-mod downloads: select gap items or download all gaps in one click; the app automatically picks the best matching file and resolves missing dependencies, then writes the files into the target instance's `<instance directory>/mods` after user confirmation. All release channels are included by default.
- Target platforms for the first version: Windows, Linux and macOS.

## What is in place

- Three production projects (`App`, `Core`, `Infrastructure`) and two test projects; dependencies flow `App → Infrastructure → Core`.
- `Program` is the composition root: it loads JSON configuration from `Settings`, registers dependency injection and wires up file logging.
- `AppSettings.json` persists the theme mode (System, Light, Dark) and Toast options (position, maximum count, duration); `LogSettings.json` persists log options. Neither has a settings UI yet.
- A global Toast layer shows transient toasts with a progress bar, configurable position, maximum count and duration, pauses on hover, and runs a click callback before closing. Unhandled UI-thread exceptions and unobserved task exceptions are surfaced through Toast notifications.
- The theme mode is applied to the application theme at startup.
- File logs go to `Logs/Latest.log`, which is rotated to a timestamped file at startup when it already has content; unhandled exceptions go to `UnhandledException.txt` and are surfaced through Toast notifications with their message and log path.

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
│   ├── ModAtlas.Core           domain models, rules and use cases (DI placeholder only)
│   └── ModAtlas.Infrastructure data directories, file logging and unhandled-exception handling
├── tests/
│   ├── ModAtlas.Core.Tests
│   └── ModAtlas.Infrastructure.Tests
└── docs/
    ├── product.md              product notes
    └── architecture.md         architecture notes
```

Dependencies flow `App → Infrastructure → Core`, and each test project references its corresponding production project. There are no domain models or use cases yet.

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
├── Datas/        # reserved for future application data
├── Logs/         # Latest.log and time-rotated logs
├── Settings/     # AppSettings.json, LogSettings.json
└── UnhandledException.txt
```

The two JSON files under `Settings` are written when the corresponding option changes, and `UnhandledException.txt` is only generated when an unhandled exception is caught. Logs keep at most five log files, including `Latest.log`, by default and use `Information` as the minimum level. See the [architecture notes](docs/architecture.md) for implementation details.

## Scope

The first version does not include: Forge, NeoForge or Quilt support; instance launch; or modpack import/export. Core analysis works offline; online lookup and missing-mod downloads are optional enhancements, and CurseForge requires the user's own API Key.

## License

[MIT](LICENSE) © 2026 xiting910
