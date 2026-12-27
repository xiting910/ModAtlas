# 架构说明

本文描述 ModAtlas 当前的工程实现，对应“项目骨架”阶段。功能规划见[产品说明](product.md)。

## 项目结构

| 项目                                  | 职责                                                    |
| ------------------------------------- | ------------------------------------------------------- |
| `src/ModAtlas.App`                    | Avalonia 桌面客户端、组合根、选项、视图与视图模型       |
| `src/ModAtlas.Core`                   | 领域模型、规则与用例；当前只有空的 `AddCore()` 注册占位 |
| `src/ModAtlas.Infrastructure`         | 数据目录、文件日志与未处理异常记录                      |
| `tests/ModAtlas.Core.Tests`           | `Core` 的测试（目前仅一个冒烟测试）                     |
| `tests/ModAtlas.Infrastructure.Tests` | `Infrastructure` 的测试（目前仅一个冒烟测试）           |

依赖关系：

```text
ModAtlas.App                      ──> ModAtlas.Infrastructure ──> ModAtlas.Core
tests/ModAtlas.Core.Tests         ──> ModAtlas.Core
tests/ModAtlas.Infrastructure.Tests ──> ModAtlas.Infrastructure
```

`Directory.Build.props` 统一设置 `net11.0`、`Nullable`、`EnforceCodeStyleInBuild` 和集中包管理；`Directory.Packages.props` 管理包版本。`ModAtlas.Core` 与 `ModAtlas.Infrastructure` 生成 XML 文档文件。代码风格与 XML 文档注释要求见 [AGENTS.md](../AGENTS.md)。

## 启动与组合根

1. `ModAtlas.App.Program.Main` 注册 `AppDomain.CurrentDomain.UnhandledException`，然后读取 `FileSystem.Settings` 下所有 `*.json`，构造 `IConfiguration`。
2. 创建 `ServiceCollection`，注册 `IConfiguration` 与 `AddLogging(builder => builder.AddFileLogger())`，再调用 `AddCore()`、`AddInfrastructure()`、`AddApp()`；构建容器时开启 `ValidateScopes` 和 `ValidateOnBuild`。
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

目前两个测试项目各有一个 `SmokeTest`（只断言 `true`），没有覆盖产品行为。构建与测试命令见 [README](../README.md#快速开始)。
