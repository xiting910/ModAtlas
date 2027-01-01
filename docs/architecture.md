# 架构说明

本文描述 ModAtlas 当前的工程实现，对应“项目骨架 + Core 契约”阶段。功能规划见[产品说明](product.md)。

## 项目结构

| 项目                                  | 职责                                                         |
| ------------------------------------- | ------------------------------------------------------------ |
| `src/ModAtlas.App`                    | Avalonia 桌面客户端、组合根、选项、视图与视图模型            |
| `src/ModAtlas.Core`                   | 领域模型与接口契约；尚无实现，也没有 DI 注册扩展             |
| `src/ModAtlas.Infrastructure`         | 数据目录、文件日志、未处理异常记录，以及后续的 Core 接口实现 |
| `tests/ModAtlas.Core.Tests`           | `Core` 的测试（目前仅一个冒烟测试）                          |
| `tests/ModAtlas.Infrastructure.Tests` | `Infrastructure` 的测试（目前仅一个冒烟测试）                |

依赖关系：

```text
ModAtlas.App                      ──> ModAtlas.Infrastructure ──> ModAtlas.Core
tests/ModAtlas.Core.Tests         ──> ModAtlas.Core
tests/ModAtlas.Infrastructure.Tests ──> ModAtlas.Infrastructure
```

`Directory.Build.props` 统一设置 `net11.0`、`Nullable`、`EnforceCodeStyleInBuild` 和集中包管理；`Directory.Packages.props` 管理包版本。`ModAtlas.Core` 与 `ModAtlas.Infrastructure` 生成 XML 文档文件。代码风格与 XML 文档注释要求见 [AGENTS.md](../AGENTS.md)。

## Core 模型与接口契约

Core 只放模型与接口，不包含文件、JSON 或网络操作；所有接口的具体实现放在 `ModAtlas.Infrastructure`，并在 `AddInfrastructure()` 中注册。以下为已确认的设计约定，相关实现尚未完成。

### 模型

| 类型                                                                                        | 说明                                                                                                                                                                  |
| ------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `ModId`                                                                                     | `readonly record struct`，构造时去除首尾空白并转为小写；作为模组比较、规则集合与字典的键。                                                                            |
| `ModEntry(ModId Id, string Name)`                                                           | 顶层模组条目；只保存 mod id 与名称，不保存版本号，界面不显示版本。                                                                                                    |
| `ModLoaderType`                                                                             | 枚举，当前只有 `Fabric` 与 `NeoForge`。                                                                                                                               |
| `GameInstance`                                                                              | `Path`、`Name`（`internal set`，只能经实例管理器修改）、`GameVersion`、`ModLoaderVersion`、`ModLoaderType`、`Mods`，以及 `SearchMod(ModId, out ModEntry?)` 查询方法。 |
| `GameInstanceScanResult(int LoadedCount, IReadOnlyCollection<string> UnsupportedInstances)` | 一次扫描的结果，包含成功加载数量和不受支持实例的路径列表。                                                                                                            |

### 接口与实现约定

- `IGameInstanceManager` 由 Infrastructure 实现，作为实例记录与扫描的统一入口：
  - `GameInstances` 暴露当前已加载并记录的受支持实例列表；管理器负责加载已持久化的实例记录，外部不需要读写实例记录文件。
  - `ScanGameInstancesAsync(path, onError, cancellationToken)` 异步扫描指定目录：发现的受支持实例追加到 `GameInstances` 并自动持久化，重复路径去重；解析到加载器但不属于 Fabric/NeoForge 的实例路径放入返回结果的 `UnsupportedInstances`，不记录为可用实例；缺少实例元数据或 `mods` 目录的目录直接忽略。
  - 实例目录的版本 JSON 约定：读取实例目录内与目录同名的 `<实例名>.json`；Minecraft 版本取 `clientVersion`；Fabric 加载器版本取 `net.fabricmc:fabric-loader:<version>`；NeoForge 加载器版本取 `net.neoforged.fancymodloader:loader:<version>` 或 `net.neoforged:neoforge:<version>`；目录必须存在 `mods` 子目录，加载器版本取不到则不认定为实例。
  - 由管理器根据 `GameInstance.ModLoaderType` 在内部选择对应的 `IModLoader` 实现读取顶层模组并填入 `GameInstance.Mods`，调用方不需要选择加载器。
  - `SetGameInstanceName`、`RemoveGameInstance`、`ClearGameInstances` 同步修改内存中的实例集合与持久化记录；目录被删除或移走的实例记录保留并提示失效，由用户决定是否移除。
  - 扫描或读取中的异常由实现类通过 `ILogger` 记录，并调用 UI 传入的 `onError` 回调（界面据此显示 Toast）；单条失败不中断整体扫描。
- `IModLoader` 由 Infrastructure 分别为 Fabric 与 NeoForge 实现：
  - `Type` 声明加载器类型，供实例管理器匹配；
  - `LoadModsAsync(path, onError, cancellationToken)` 的 `path` 指向实例的 `mods` 目录，只枚举顶层 `.jar`，读取对应加载器元数据中的模组 id 与名称（Fabric 读 `fabric.mod.json`，NeoForge 读 `META-INF/neoforge.mods.toml` 或 `META-INF/mods.toml`）；
  - 不递归 JAR-in-JAR 内嵌模组，不解析依赖声明和 `provides`，不读取版本号；
  - 单个 JAR 读取失败通过 `ILogger` 记录并调用 `onError`，继续处理其余 JAR。
- `IModRules` 与 `ISubstitutionSet` 由 Infrastructure 实现为全局单例：
  - `IgnoredMods` 是 `ModId` 集合，提供单个/批量添加、单个/批量移除和清空操作；`SubstitutionGroups` 暴露全部同类组的 `ISubstitutionSet` 实例，支持创建、单个/批量删除和清空组；
  - 每个 `ISubstitutionSet` 实现 `IReadOnlySet<ModId>`，带有 `Guid Id`、可读写的 `Name`，以及 `Add`、`AddRange`、`Remove`、`RemoveRange`、`Clear`；不同组允许包含相同的 mod id；
  - 对忽略列表、同类组及其成员的每一次修改（包括 `ISubstitutionSet.Name` 的设置）都会自动持久化，调用方不需要显式保存；具体存储文件格式与写入失败处理随实现定稿，并补充到本文档。
- 比较不在 Core 中提供独立服务：界面逐个检查参考实例的顶层 mod id，忽略列表中的 id 直接跳过；对剩余 id 调用目标实例的 `GameInstance.SearchMod` 判断是否存在；不存在时，从 `IModRules.SubstitutionGroups` 找出所有包含该 id 的组，把组内其他成员（排除该 id 自身与忽略项）去重合并为候选，再逐个用 `SearchMod` 检查目标实例；有命中则为“已有同类替代”并列出命中 id，否则为“缺失”缺口并给出候选。
- 错误的处理方式统一为：实现类通过 `ILogger` 写日志，并通过 `onError` 回调把异常交给界面显示 Toast；Core 不定义额外的诊断结果模型。
- 接口的详细约定写在本文件与[产品说明](product.md)，XML 文档注释保持简短。

## 启动与组合根

1. `ModAtlas.App.Program.Main` 注册 `AppDomain.CurrentDomain.UnhandledException`，然后读取 `FileSystem.Settings` 下所有 `*.json`，构造 `IConfiguration`。
2. 创建 `ServiceCollection`，注册 `IConfiguration` 与 `AddLogging(builder => builder.AddFileLogger())`，再调用 `AddInfrastructure()`、`AddApp()`；构建容器时开启 `ValidateScopes` 和 `ValidateOnBuild`。Core 不再提供 `AddCore()` 扩展。
3. 通过 `App.InjectServiceProvider` 保存容器，使用 `AppBuilder.Configure<App>()`（`UsePlatformDetect`、`WithInterFont`、`LogToTrace`）启动经典桌面生命周期。
4. `App.OnFrameworkInitializationCompleted` 注册 Avalonia UI 线程与 `TaskScheduler.UnobservedTaskException` 的异常处理，把 `MainWindow` 的 `DataContext` 设为 `MainViewModel`，并调用 `ApplyTheme(AppOptions.ThemeMode)`。

## 数据目录

`FileSystem` 的静态构造函数在首次访问时创建并固定目录结构：

```text
<数据根目录>/
├── Datas/
├── Logs/
└── Settings/
```

- 数据根目录优先取环境变量 `ModAtlas_Data_Root_Dir`（非空且非空白时）。
- 没有该环境变量时，使用 `Environment.SpecialFolder.ApplicationData` 下的 `ModAtlas` 目录（以 `SpecialFolderOption.Create` 获取）。在 Windows 上通常是 `%APPDATA%\ModAtlas`。
- `Datas`、`Logs`、`Settings` 三个子目录都会被创建；`UnhandledException.txt` 直接位于数据根目录。
- 静态构造函数中的 I/O 失败会以 `TypeInitializationException` 传播，同一进程内后续访问仍会失败（fail-fast 设计）。
- `Datas` 预留给业务数据（实例记录、Mod 规则等），具体文件格式与布局随对应实现确定。

## 配置

`Settings` 目录下的 JSON 文件由 `Program` 全部加入 `IConfiguration`。选项类从对应的配置节读取值；配置文件在选项属性被修改时才写入，首次启动不会生成。

### AppSettings.json

由 `AppOptions` 写入，形如：

```json
{
  "AppOptions": {
    "ThemeMode": "System",
    "ToastPosition": "BottomRight",
    "MaxToastCount": 3,
    "ToastDurationSeconds": 5
  }
}
```

- `ThemeMode`：`System`、`Light`、`Dark`，默认 `System`。启动时由 `App.ApplyTheme` 映射到 `RequestedThemeVariant`；目前没有设置界面，修改该属性后也不会自动重新应用主题。
- `ToastPosition`：`TopLeft`、`TopCenter`、`TopRight`、`BottomLeft`、`BottomCenter`、`BottomRight`，默认 `BottomRight`。
- `MaxToastCount`：默认 3，读取配置时限制在 0–5。
- `ToastDurationSeconds`：默认 5.0，读取配置时限制在 0–10。
- 写入时四个字段会一起保存；写入失败记录 Warning 日志。

### LogSettings.json

由 `FileLoggerOptions` 写入，形如：

```json
{
  "FileLoggerOptions": {
    "MaxLogFileCount": 5,
    "MinLevel": "Information"
  }
}
```

- `MaxLogFileCount`：默认 5，读取配置时限制在 1–10；该数量包含 `Latest.log`。
- `MinLevel`：默认 `Information`；只有大于等于该级别的日志才会写入文件。
- 写入失败会被忽略。

## 文件日志

- `AddFileLogger()` 把内部的 `FileLoggerProvider` 注册为 `ILoggerProvider`；`AddInfrastructure()` 注册 `TimeProvider.System` 与 `FileLoggerOptions`。
- `FileLoggerProvider` 构造时执行轮转：若 `Logs/Latest.log` 存在且有内容，先按本地时间重命名为 `yyyy-MM-dd_HHmmss.log`；然后按文件名降序保留最多 `MaxLogFileCount - 1` 个旧日志，其余删除。
- 日志进入无界 `Channel<string>`，由后台任务依次写入 `Latest.log`（UTF-8，无 BOM），每次写入后刷新。写入异常被忽略。
- 单行格式：`[yyyy-MM-dd HH:mm:ss.fff] [Level] [Category] (EventId EventName) message exception`。
- `IsEnabled` 要求级别不低于 `MinLevel` 且不是 `LogLevel.None`；不支持日志作用域，`BeginScope` 返回 `null`。
- 日志目录不可用时会回退到 `AppContext.BaseDirectory` 下的 `Latest.log`。
- Provider 释放时完成通道并等待后台写入结束。

## 未处理异常

- `Program` 订阅 `AppDomain.UnhandledException`，把 `e.IsTerminating` 与异常对象交给 `UnhandledExceptionHelper.HandleException`。
- `App` 订阅 Avalonia 的 `Dispatcher.UIThread.UnhandledException`：写入异常记录后，通过 `ToastViewModel.Show` 提示异常消息与 `UnhandledException.txt` 路径，再把 `e.Handled` 设为 `true`。
- `App` 还订阅 `TaskScheduler.UnobservedTaskException`：写入异常记录后，经 `Dispatcher.UIThread.Post` 调用 `ToastViewModel.Show` 提示异常消息与日志路径，然后调用 `SetObserved`。
- `UnhandledExceptionHelper` 使用锁串行追加到数据根目录的 `UnhandledException.txt`；每条记录包含本地时间、`[Terminating]` 或 `[Non-Terminating]` 标记以及异常全文，写入失败会被忽略。
- `UnhandledException.txt` 只在记录到异常时创建；无法取得数据根目录时回退到 `AppContext.BaseDirectory`。

## Toast 提示层

- `ToastViewModel` 是单例，由 `MainViewModel.Toast` 暴露。`MainView` 中只有一个绑定到该属性的 `ContentControl`；`ViewLocator` 按 `*ViewModel → *View` 的命名规则实例化 `ToastView`。
- 入口是 `Show(string message, Action? clickAction = null)`。显示时长小于等于 0 或最大条数小于等于 0 时直接返回；达到最大条数时移除最早的一条。
- 位置取自 `AppOptions.ToastPosition`，决定靠上或靠下以及左、中、右对齐；`ToastPosition` 变化时会更新。
- `DispatcherTimer` 每 50 ms 刷新所有提示的剩余时间与进度条，时间耗尽后自动移除。鼠标进入提示时暂停该条倒计时，离开后恢复。
- 点击提示会执行可选回调并立即关闭；回调异常记录为 Warning 日志。
- `App` 的 UI 线程异常处理直接调用 `Show`；未观察到的任务异常通过 `Dispatcher.UIThread.Post` 调用 `Show`。

## 测试

目前两个测试项目各有一个 `SmokeTest`（只断言 `true`），没有覆盖产品行为。Core 的模型行为（`ModId` 规范化、`GameInstance` 校验、`SearchMod`）以及 Infrastructure 中的实例加载器、模组加载器和规则持久化实现都还没有测试覆盖。构建与测试命令见 [README](../README.md#快速开始)。
