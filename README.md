# ModAtlas

**简体中文** | [English](README.en.md)

[![.NET 11](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Avalonia 12](https://img.shields.io/badge/Avalonia-12-8B44AC)](https://avaloniaui.net/)
[![License: MIT](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

**Minecraft 模组跨版本对照客户端。**

ModAtlas 面向同时维护多个 Minecraft 实例的玩家：手动添加目录并扫描发现实例，任选一个实例作为参考，查看其他实例缺少哪些模组；通过全局忽略列表和自定义的同类模组组寻找候选替代，并可按需在 Modrinth、CurseForge 按指定 mod id 查询目标游戏版本与加载器（Fabric 或 NeoForge）下的构建，或直接下载缺失模组与选中的候选替代。

> **当前阶段：工程骨架 + Core 契约 + Infrastructure 骨架。** 已有 .NET 11 / Avalonia 12 解决方案、依赖注入、配置、主题、文件日志、未处理异常记录和全局 Toast 提示层；Core 层已定义实例、模组、规则和替代组的模型与接口契约，Infrastructure 层已建立实例管理器、检测器、加载器、规则与替代组的类骨架及 DI 注册，但检测、模组加载和规则持久化等实现尚未完成；实例发现、缺口比较、忽略列表、同类组、在线查询与缺失模组下载功能尚不可用。主窗口目前只承载 Toast 层，没有业务内容。

文档：[文档导航](docs/README.md) · [产品说明](docs/product.md) · [架构说明](docs/architecture.md)

## 规划中的能力

- 手动添加目录，并从添加的目录中扫描发现实例；目录同时存在 `mods` 子目录、存在同名版本 JSON、能读出 Minecraft 本体版本、加载器标识和加载器版本才算实例；第一版只支持开启版本隔离、使用实例目录内展开版本 JSON（`clientVersion` 字段，PCL/HMCL 等）的实例，不处理共享 `.minecraft/mods` 布局和 `inheritsFrom` 继承版本 JSON；`.minecraft` 这类启动器根目录本身不计为实例；只记录实例文件夹路径。扫描发现的实例记录（路径、名称）自动持久化，应用启动时加载并重新检测版本和加载器；实例名称可通过实例管理器修改并自动持久化；加载失败的记录不保留，由加载接口返回给调用方记录日志并显示 Toast。
- 只读取每个实例自己的 `<实例目录>/mods`，不读取或合并其他位置的 `mods`。
- 第一版支持 Fabric 与 NeoForge：只读取 `mods` 目录下顶层 JAR 的加载器元数据（Fabric 的 `fabric.mod.json`，NeoForge 的 `mods.toml` / `neoforge.mods.toml`）中的 mod id 与名称，不读取版本号、不递归内嵌 JAR、不解析本地依赖；单个 JAR 读取失败不中断扫描。能读出游戏版本但无法确认受支持加载器时（包括原版、Forge、Quilt 等），作为不支持实例返回并排除。
- 任选实例作为参考实例，按 mod id 比较缺口（忽略版本差异）；结果区分缺失和已有同类替代信息项；不进行功能模组/前置库分类，也不识别已内嵌提供项。
- 全局忽略列表：按 mod id 手动维护并自动持久化，被忽略的 mod id 在比较两侧以及已有替代判断、候选替代、下载中统一过滤。
- 用户手动定义、命名并自动持久化的全局同类模组组：不同组可以重叠包含相同 mod id；某个 id 缺失时展示所有包含它的组内其他成员的并集作为候选替代，并排除忽略项。
- 可选地通过 Modrinth 与 CurseForge，按明确指定的 mod id（缺口条目或候选替代条目）查询目标游戏版本与加载器（Fabric 或 NeoForge）下的可用构建，并记录来源、查询时间和发布通道。
- 在线查询与下载优先使用 Modrinth，找不到可用构建时再查 CurseForge。
- CurseForge 使用用户自己的 API Key：可在设置页粘贴（首次查询时验证）或通过环境变量提供；设置页保存的 Key 使用操作系统凭据加密（Windows DPAPI、macOS Keychain、Linux keyring），未提供 Key 时 CurseForge 不可用。
- 支持缺失模组下载：可勾选缺口条目、下载选中的候选替代，也可一键下载全部缺口；自动选出与目标版本、加载器匹配的最新构建，并基于在线构建元数据递归解析必需依赖（对比实例已直接安装的顶层模组和被忽略的依赖不加入），经用户确认后下载并写入目标实例的 `<实例目录>/mods`；默认包含全部发布通道。
- 第一版目标平台为 Windows、Linux 和 macOS。

## 当前已具备

- 三个生产项目（`App`、`Core`、`Infrastructure`）与两个测试项目；依赖方向为 `App → Infrastructure → Core`。
- `Program` 是组合根：读取 `Settings` 目录下的 JSON 配置，注册依赖注入并接入文件日志。
- `AppSettings.json` 持久化主题模式（跟随系统、浅色、深色）和 Toast 选项（位置、最大条数、显示时长）；`LogSettings.json` 持久化日志选项。两者目前都没有设置界面。
- 全局 Toast 提示层：显示带进度条的短暂提示，支持配置位置、最大条数和显示时长，鼠标悬停时暂停，点击可执行回调并关闭；UI 线程未处理异常和未观察到的任务异常会通过 Toast 提示。
- 主题模式在启动时应用到应用主题。
- 文件日志写入 `Logs/Latest.log`，启动时把已有的最新日志按时间轮转；未处理异常写入 `UnhandledException.txt`，并通过 Toast 提示异常消息与日志路径。
- Core 层已定义 `ModId`、`ModEntry`、`StoredGameInstance`、`GameInstance` 等模型，以及 `IGameInstanceDetector`、`IGameInstanceManager`、`IModLoader`、`IModRules`、`ISubstitutionSet` 接口契约。
- Infrastructure 层已建立 `GameInstanceManager`、`GameInstanceDetector`、`FabricModLoader`、`NeoForgeModLoader`、`ModRules`、`SubstitutionSet` 的类骨架并完成 DI 注册；其中检测、模组加载、规则与替代组持久化等方法仍是待实现骨架。

## 技术栈

- .NET 11（`net11.0`）；SDK 由 `global.json` 固定为 11.0.100，允许 `latestFeature` 滚动，不允许预览版。
- Avalonia 12.2.2、Fluent 主题、CommunityToolkit.Mvvm 8.4.2
- Microsoft.Extensions.DependencyInjection / Logging / Configuration.Json 11.0.1
- xUnit v3 4.0.4、Moq 4.21.0，使用 Microsoft Testing Platform
- Downloader 7.1.1（`ModAtlas.Infrastructure` 已引用，暂未使用）
- 包版本集中管理：`Directory.Packages.props`

## 解决方案结构

```text
ModAtlas.slnx
├── src/
│   ├── ModAtlas.App             Avalonia 桌面客户端与组合根
│   ├── ModAtlas.Core            领域模型与接口契约（不含文件、JSON 与网络操作）
│   └── ModAtlas.Infrastructure  数据目录、文件日志、未处理异常处理，以及 Core 接口实现骨架
├── tests/
│   ├── ModAtlas.Core.Tests
│   └── ModAtlas.Infrastructure.Tests
└── docs/
    ├── product.md               产品说明
    └── architecture.md          架构说明
```

依赖方向为 `App → Infrastructure → Core`，两个测试项目分别引用对应的生产项目。当前已有 Core 模型与接口契约及部分 Infrastructure 实现骨架，尚无完整业务功能。

## 快速开始

需要 .NET 11 SDK。仓库根目录的 `global.json` 已指定 SDK 版本和测试运行器。

```powershell
dotnet restore ModAtlas.slnx
dotnet build ModAtlas.slnx
dotnet run --project src/ModAtlas.App/ModAtlas.App.csproj
```

测试：

```powershell
dotnet test ModAtlas.slnx
```

`ModAtlas.Core.Tests` 已包含 `ModId` 的模型单元测试；`ModAtlas.Infrastructure.Tests` 目前仍只有冒烟测试；业务功能尚未实现。第一版目标平台为 Windows、Linux 和 macOS，项目文件声明了 `win-x64`、`linux-x64`、`osx-x64` 运行时标识；实际平台支持仍以发布验证为准。

## 数据目录

首次启动会创建数据目录。默认位置由 `Environment.SpecialFolder.ApplicationData` 决定，在 Windows 上通常是 `%APPDATA%\ModAtlas`；也可以通过环境变量 `ModAtlas_Data_Root_Dir` 覆盖。

```text
ModAtlas/
├── Datas/        # 实例记录（GameInstances.json）与后续 Mod 规则等业务数据
├── Logs/         # Latest.log 与按时间轮转的日志
├── Settings/     # AppSettings.json、LogSettings.json
└── UnhandledException.txt
```

`Settings` 下的两个 JSON 文件在对应选项发生修改时写入，`UnhandledException.txt` 仅在捕获未处理异常时生成。日志默认最多保留 5 个日志文件（含 `Latest.log`），最低级别为 `Information`。更多实现细节见[架构说明](docs/architecture.md)。

## 范围边界

第一版不包含：Forge、Quilt 等其他加载器支持（识别后记为不支持并排除）；未开启版本隔离的共享 `.minecraft/mods` 布局和 `inheritsFrom` 继承版本 JSON；模组类型识别与自动分类；内嵌模组（JAR-in-JAR）与已内嵌提供项识别；本地 JAR 依赖元数据解析；其他启动器的实例元数据来源；对任意 mod id 的在线搜索；实例启动；整合包导入导出。核心分析流程离线可用，在线查询与缺失模组下载是可选增强；CurseForge 需要用户自己的 API Key。

## 许可证

[MIT](LICENSE) © 2026 xiting910
