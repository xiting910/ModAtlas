# ModAtlas

**简体中文** | [English](README.en.md)

[![.NET 11](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Avalonia 12](https://img.shields.io/badge/Avalonia-12-8B44AC)](https://avaloniaui.net/)
[![License: MIT](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

**Minecraft 模组跨版本对照客户端。**

ModAtlas 面向同时维护多个 Minecraft 实例的玩家：手动添加目录并扫描发现实例，任选一个实例作为参考，查看其他实例缺少哪些模组；再通过自定义的同类模组组寻找候选替代，并可按需在 Modrinth、CurseForge 查询目标游戏版本下的 Fabric 构建，或直接下载缺失模组。

> **当前阶段：工程骨架。** 已有 .NET 11 / Avalonia 12 解决方案、依赖注入、配置、主题、文件日志、未处理异常记录和全局 Toast 提示层；实例发现、模组扫描、版本比较、同类组、在线查询与缺失模组下载尚未实现。主窗口目前只承载 Toast 层，没有业务内容。

文档：[文档导航](docs/README.md) · [产品说明](docs/product.md) · [架构说明](docs/architecture.md)

## 规划中的能力

- 手动添加目录，并从添加的目录中扫描发现实例；不要求固定的 `.minecraft/versions` 目录结构。
- 只读取每个实例自己的 `<实例目录>/mods`，不读取或合并其他位置的 `mods`。
- 第一版只支持 Fabric：读取模组 JAR 内 `fabric.mod.json` 的 `id`、`version`、`depends` 等信息，并识别 JAR-in-JAR 内嵌模组。
- 任选实例作为参考实例，按 mod id 比较缺口（忽略版本差异）；区分功能模组、前置库与已内嵌提供项，自动判定结果允许用户手动修改。
- 用户手动定义并持久化同类模组组：把可在不同版本间互相替代的 mod id 归为一组，某个 id 缺失时展示同组候选替代。
- 可选地通过 Modrinth 与 CurseForge 查询缺口模组在目标游戏版本、Fabric 加载器下是否有可用构建，并记录来源、查询时间和发布通道。
- 在线查询与下载优先使用 Modrinth，找不到可用构建时再查 CurseForge。
- CurseForge 使用用户自己的 API Key：可在设置页粘贴（首次查询时验证）或通过环境变量提供；设置页保存的 Key 使用操作系统凭据加密（Windows DPAPI、macOS Keychain、Linux keyring），未提供 Key 时 CurseForge 不可用。
- 支持缺失模组下载：可勾选缺口条目下载，也可一键下载全部缺口；自动选出最匹配的文件并解析缺失依赖，经用户确认后下载并写入目标实例的 `<实例目录>/mods`；默认包含全部发布通道。
- 第一版目标平台为 Windows、Linux 和 macOS。

## 当前已具备

- 三个生产项目（`App`、`Core`、`Infrastructure`）与两个测试项目；依赖方向为 `App → Infrastructure → Core`。
- `Program` 是组合根：读取 `Settings` 目录下的 JSON 配置，注册依赖注入并接入文件日志。
- `AppSettings.json` 持久化主题模式（跟随系统、浅色、深色）和 Toast 选项（位置、最大条数、显示时长）；`LogSettings.json` 持久化日志选项。两者目前都没有设置界面。
- 全局 Toast 提示层：显示带进度条的短暂提示，支持配置位置、最大条数和显示时长，鼠标悬停时暂停，点击可执行回调并关闭；UI 线程未处理异常和未观察到的任务异常会通过 Toast 提示。
- 主题模式在启动时应用到应用主题。
- 文件日志写入 `Logs/Latest.log`，启动时把已有的最新日志按时间轮转；未处理异常写入 `UnhandledException.txt`，并通过 Toast 提示异常消息与日志路径。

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
│   ├── ModAtlas.Core            领域模型、规则与用例（当前仅有 DI 占位）
│   └── ModAtlas.Infrastructure  数据目录、文件日志与未处理异常处理
├── tests/
│   ├── ModAtlas.Core.Tests
│   └── ModAtlas.Infrastructure.Tests
└── docs/
    ├── product.md               产品说明
    └── architecture.md          架构说明
```

依赖方向为 `App → Infrastructure → Core`，两个测试项目分别引用对应的生产项目。当前阶段还没有领域模型或用例。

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

当前测试只有两个冒烟测试；业务功能尚未实现。第一版目标平台为 Windows、Linux 和 macOS，项目文件声明了 `win-x64`、`linux-x64`、`osx-x64` 运行时标识；实际平台支持仍以发布验证为准。

## 数据目录

首次启动会创建数据目录。默认位置由 `Environment.SpecialFolder.ApplicationData` 决定，在 Windows 上通常是 `%APPDATA%\ModAtlas`；也可以通过环境变量 `ModAtlas_Data_Root_Dir` 覆盖。

```text
ModAtlas/
├── Datas/        # 预留的业务数据目录
├── Logs/         # Latest.log 与按时间轮转的日志
├── Settings/     # AppSettings.json、LogSettings.json
└── UnhandledException.txt
```

`Settings` 下的两个 JSON 文件在对应选项发生修改时写入，`UnhandledException.txt` 仅在捕获未处理异常时生成。日志默认最多保留 5 个日志文件（含 `Latest.log`），最低级别为 `Information`。更多实现细节见[架构说明](docs/architecture.md)。

## 范围边界

第一版不包含：Forge、NeoForge、Quilt 支持；实例启动；整合包导入导出。核心分析流程离线可用，在线查询与缺失模组下载是可选增强；CurseForge 需要用户自己的 API Key。

## 许可证

[MIT](LICENSE) © 2026 xiting910
