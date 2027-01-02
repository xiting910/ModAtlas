# 架构说明

本文描述 ModAtlas 当前的工程实现，对应“项目骨架 + Core 契约 + Infrastructure 骨架”阶段。功能规划见[产品说明](product.md)。

## 项目结构

| 项目                                  | 职责                                                                                                 |
| ------------------------------------- | ---------------------------------------------------------------------------------------------------- |
| `src/ModAtlas.App`                    | Avalonia 桌面客户端、组合根、选项、视图与视图模型                                                    |
| `src/ModAtlas.Core`                   | 领域模型与接口契约（不含文件、JSON 与网络操作）                                                      |
| `src/ModAtlas.Infrastructure`         | 数据目录、文件日志、未处理异常记录，以及 Core 接口实现（管理器、检测器、加载器、规则等；部分待实现） |
| `tests/ModAtlas.Core.Tests`           | `Core` 模型（`ModId`）的单元测试                                                                     |
| `tests/ModAtlas.Infrastructure.Tests` | `Infrastructure` 的测试（目前仅一个冒烟测试）                                                        |

依赖关系：

```text
ModAtlas.App                      ──> ModAtlas.Infrastructure ──> ModAtlas.Core
tests/ModAtlas.Core.Tests         ──> ModAtlas.Core
tests/ModAtlas.Infrastructure.Tests ──> ModAtlas.Infrastructure
```

`Directory.Build.props` 统一设置 `net11.0`、`Nullable`、`EnforceCodeStyleInBuild` 和集中包管理；`Directory.Packages.props` 管理包版本。`ModAtlas.Core` 与 `ModAtlas.Infrastructure` 生成 XML 文档文件。代码风格与 XML 文档注释要求见 [AGENTS.md](../AGENTS.md)。

## Core 模型与接口契约

Core 只放模型与接口，不包含文件、JSON 或网络操作；所有接口的具体实现放在 `ModAtlas.Infrastructure`，并在 `AddInfrastructure()` 中注册。当前 Infrastructure 已建立管理器、检测器、加载器、规则和替代组的类骨架与 DI 注册，检测、模组加载和规则持久化等实现仍在开发中。

### 模型

| 类型                                                                                        | 说明                                                                                       |
| ------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------ |
| `ModId`                                                                                     | `readonly record struct`，构造时去除首尾空白并转为小写；作为模组比较、规则集合与字典的键。 |
| `ModEntry(ModId Id, string Name)`                                                           | 顶层模组条目；只保存 mod id 与名称，不保存版本号。                                         |
| `StoredGameInstance(string Path, string Name)`                                              | 持久化的实例记录，只保存实例路径与用户名称。                                               |
| `ModLoaderType`                                                                             | 枚举，当前只有 `Fabric` 与 `NeoForge`。                                                    |
| `GameInstance(Path, Name, GameVersion, ModLoaderVersion, ModLoaderType, Mods)`              | 不可变 record；`Mods` 是 `IReadOnlyDictionary<ModId, ModEntry>`。                          |
| `GameInstanceScanResult(int LoadedCount, IReadOnlyCollection<string> UnsupportedInstances)` | 一次扫描的结果：成功加载数量和不受支持实例的路径列表。                                     |

### 接口与实现约定

- `IGameInstanceDetector` 由 Infrastructure 实现：
  - `DetectGameVersion(path)` 判断目录是否为实例：存在 `<目录>/mods` 子目录和同名 `<目录>/<目录名>.json`，且能读出展开版本 JSON 的 `clientVersion`；不满足或读取失败返回 `null`。
  - 只在 `DetectGameVersion` 返回非空后调用 `DetectModLoaderType(path)`；识别到 Fabric 或 NeoForge 返回对应类型，无法确认受支持加载器（包括原版、Forge、Quilt 等）返回 `null`，调用方将路径放入 `UnsupportedInstances` 输出提示。
  - 第一版只支持开启版本隔离、使用实例目录内展开版本 JSON 的布局（PCL/HMCL 等，带 `clientVersion`）；不处理 `inheritsFrom` 继承版本 JSON 和共享 `.minecraft/mods` 布局。
- `IModLoader` 由 Infrastructure 为 Fabric 与 NeoForge 分别实现：
  - `Type` 声明加载器类型，供实例管理器匹配；
  - `DetectModLoaderVersion(instancePath)`：Fabric 从 `libraries` 的 `net.fabricmc:fabric-loader:<version>` 取版本；NeoForge 优先从 `arguments.game` 的 `--fml.neoForgeVersion` 取下一个值（旧版回退 `--fml.forgeVersion`），`net.neoforged.fancymodloader:loader` 的版本只是 FML 组件版本，不作为 NeoForge 版本首选；
  - `LoadModsAsync(instancePath, onError, cancellationToken)` 接收实例根目录路径，只枚举 `<实例目录>/mods` 下的顶层 `.jar`，读取加载器元数据中的 mod id 与名称（Fabric 读 `fabric.mod.json`，NeoForge 读 `META-INF/neoforge.mods.toml` 或回退 `META-INF/mods.toml`）；
  - 不递归 JAR-in-JAR 内嵌模组，不解析依赖声明和 `provides`，不读取版本号；单个 JAR 读取失败通过 `ILogger` 记录并调用 `onError`，继续处理其余 JAR。
- `IGameInstanceManager` 由 Infrastructure 实现：
  - `GameInstances` 返回 `ConcurrentDictionary<string, GameInstance>.Values`（`ICollection<GameInstance>`，其 `IsReadOnly` 为 `true`）；字典键为实例路径，使用 `FileSystem.Comparer`；
  - `LoadGameInstancesAsync(onError, cancellationToken)` 读取 `Datas/GameInstances.json`（`StoredGameInstance` 的 JSON 数组），逐条重新调用检测器确认游戏版本与加载器类型，再读取加载器版本与 Mod；加载失败的记录收集到返回的 `IReadOnlyList<StoredGameInstance>` 中供调用方记录日志和 Toast；失效记录不保留（后续保存会将其从文件移除）；
  - `ScanGameInstancesAsync(path, onError, cancellationToken)` 递归扫描目录；检测到实例后不再深入该目录；跳过 `IgnoredDirectories` 中的目录（`.git`、`.config`、`node_modules`、`assets`、`libraries`、`logs`、`Code`）；成功加载数量大于 0 时保存一次；
  - 同一路径再次加载时保留原 `Name`，只更新 `GameVersion`、`ModLoaderVersion`、`ModLoaderType` 和 `Mods`；
  - `SetGameInstanceName(path, name)` 用 `with` 更新名称并保存；`RemoveGameInstance(path)`、`ClearGameInstances()` 修改后保存；路径不存在时 `SearchMod` 与 `SetGameInstanceName` 抛 `InvalidOperationException`；
  - `SearchMod(modId, gameInstancePath, out modEntry)` 先在实例的 `Mods` 中查同一 mod id，找不到再遍历所有包含该 mod id 的同类组，返回目标实例中已安装的同类替代；忽略列表与同类组互不影响，`SearchMod` 本身不处理忽略列表，调用方应先过滤，调试期用 `Debug.Assert` 检查未传入被忽略的 mod id；
  - 扫描/加载异常通过 `ILogger` 记录并调用 `onError`，单条失败不中断整体扫描；文件整体读取失败通过 `onError`/日志报告并返回已收集的失败记录。
- `IModRules` 与 `ISubstitutionSet` 由 Infrastructure 实现为全局单例：
  - `IgnoredMods` 是 `ModId` 集合，支持单个/批量添加、单个/批量移除和清空；
  - `SubstitutionGroups` 暴露全部同类组的 `ISubstitutionSet`，支持创建、单个/批量删除和清空组；每个组有 `Guid Id`、可读写的 `Name` 和 `IReadOnlySet<ModId>` 成员集合，支持 `Add`/`AddRange`/`Remove`/`RemoveRange`/`Clear`；不同组允许重叠；
  - 所有修改（包括 `ISubstitutionSet.Name` 设置）都会自动持久化，调用方不需要显式保存；当前 `ModRules`/`SubstitutionSet` 仍是待实现骨架，存储格式与写入策略尚未定稿。
- 比较不在 Core 中提供独立服务：界面先用全局忽略列表跳过被忽略的 mod id，再调用 `IGameInstanceManager.SearchMod` 判断是否存在同一 mod 或同类替代；候选替代由界面从 `IModRules.SubstitutionGroups` 中取包含该缺口 id 的组内其他成员并集（再排除忽略项）得出。
- 错误处理统一为：实现类通过 `ILogger` 记录日志，并通过 `onError` 回调把异常交给界面显示 Toast；加载持久化记录时检测失败的条目通过 `LoadGameInstancesAsync` 返回的失败列表交给调用方处理；Core 不定义额外诊断结果模型。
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
- `Datas` 存放业务数据；实例记录保存在 `Datas/GameInstances.json`，内容为 `StoredGameInstance` 的 JSON 数组（字段 `Path`、`Name`）；Mod 规则等其他业务数据的格式待对应实现定稿。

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

`tests/ModAtlas.Core.Tests` 目前只覆盖 `ModId` 的规范化、相等性、哈希码、`ToString` 与参数校验；`tests/ModAtlas.Infrastructure.Tests` 仍只有一个 `SmokeTest`。实例检测器、Fabric/NeoForge 加载器、管理器、规则与替代组的实现目前都还没有测试覆盖。构建与测试命令见 [README](../README.md#快速开始)。
