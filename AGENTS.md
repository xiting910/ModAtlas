# AGENTS.md

本文件面向在本工作区工作的 AI agent，对本工作区的分析和改动都必须遵守这里的约定。

## 开始之前

- 先阅读 [docs/README.md](docs/README.md)，按其中的导航阅读与本次工作相关的文档。
- 功能范围、产品规则与边界以 [docs/product.md](docs/product.md) 为准；当前工程实现以 [docs/architecture.md](docs/architecture.md) 为准。不要仅凭本文件推断这些细节。

## 工作区

- 项目：ModAtlas，Minecraft 模组跨版本对照客户端（.NET 11 + Avalonia 12）。
- 生产代码位于 `src/`：`ModAtlas.App`（Avalonia UI、组合根）、`ModAtlas.Infrastructure`（数据目录、文件日志、未处理异常处理，以及 Core 接口的具体实现；扫描与在线来源待实现）、`ModAtlas.Core`（领域模型与接口契约，当前尚无具体实现）。测试位于 `tests/`。
- `README.md` 与 `README.en.md` 是面向用户的说明，需要同步维护。

## 开发约定

- **代码风格以 `.editorconfig` 为准**：根目录 `.editorconfig` 是该仓库代码风格的唯一权威。每一条规则都必须遵守，严重级别为 `suggestion` 的规则也不例外。
- 遵守 `Directory.Build.props` 中的现有设置，不削弱分析器、代码风格检查或警告。
- 包版本统一写在 `Directory.Packages.props`，不在 `.csproj` 中写 `Version`。

## XML 文档注释

适用于仓库内所有 C# 源码。新增或修改代码时，同时补齐或更新对应的 XML 文档注释。

- **全覆盖**：每个类型（class / struct / record / interface / enum / delegate 等，含嵌套类型）和每个成员（字段、常量、属性、索引器、构造函数、方法、事件、枚举成员等），不论访问级别和成员类型，都必须有 IDE 可识别的 XML 文档注释（在声明之前的 `///` 注释）。
- **语言**：注释正文用中文，标点用英文半角（`,`, `.`, `:`, `;`, `()` 等），不用全角标点。
- **简短**：用 `<summary>` 简短说明，默认不写 `<remarks>`，除非确有必要。
- **按签名补标签**：
  - 有参数：每个参数写 `<param name="参数名">说明</param>`；
  - 有返回值：返回类型不是 `void`、`Task` 或 `ValueTask` 时写 `<returns>说明</returns>`（`Task<T>` 这种要写）；
  - 会抛出异常：写 `<exception cref="异常类型">说明</exception>`；
  - 有泛型参数：写 `<typeparam name="T">说明</typeparam>`。
- **引用写法**：
  - 引用类型或成员用 `<see cref="类型或成员"/>`；
  - 引用关键字用 `<see langword="null"/>` / `<see langword="true"/>` 等；
  - 引用参数用 `<paramref name="参数名"/>`；
  - 引用泛型参数用 `<typeparamref name="T"/>`。
- **继承文档**：实现接口成员或重写基类成员时优先用 `<inheritdoc/>`，没有可继承的文档时按上述要求写完整。
- **方法体内少注释**：让代码自解释，默认不写行内注释，只在解释不明显的意图或原因时写必要的注释，但不复述代码。
