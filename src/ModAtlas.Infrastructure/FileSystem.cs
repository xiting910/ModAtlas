using System;
using System.IO;
using System.Text.Json;

namespace ModAtlas.Infrastructure;

/// <summary>
/// 文件系统静态类, 统一管理程序数据目录和日志目录, 并提供用于 JSON 序列化和反序列化的选项
/// </summary>
public static class FileSystem
{
    /// <summary>
    /// 程序数据根目录的环境变量名
    /// </summary>
    public const string AppDataRootDirVariable = $"{nameof(ModAtlas)}_Data_Root_Dir";

    /// <summary>
    /// JSON 文件后缀名
    /// </summary>
    public const string JsonFileSuffix = ".json";

    /// <summary>
    /// 日志后缀名
    /// </summary>
    public const string LogFileSuffix = ".log";

    /// <summary>
    /// 获取用于文件系统的字符串比较器
    /// </summary>
    public static StringComparer Comparer { get; }

    /// <summary>
    /// 获取程序数据根目录
    /// </summary>
    public static DirectoryInfo AppDataRootDirectory { get; }

    /// <summary>
    /// 获取数据目录
    /// </summary>
    public static DirectoryInfo Datas { get; }

    /// <summary>
    /// 获取程序日志目录
    /// </summary>
    public static DirectoryInfo Logs { get; }

    /// <summary>
    /// 获取程序设置目录
    /// </summary>
    public static DirectoryInfo Settings { get; }

    /// <summary>
    /// 获取用于 JSON 序列化和反序列化的选项
    /// </summary>
    public static JsonSerializerOptions JsonSerializerOptions { get; }

    /// <summary>
    /// 静态构造函数, 确保在第一次访问任何成员之前, 初始化相关的属性并创建必要的目录
    /// </summary>
    /// <remarks><para>
    /// 本方法中的 I/O 操作可能失败, 此时 CLR 会将异常包装为 <see cref="TypeInitializationException"/>
    /// 抛出, 之后对本类的任何访问都会再次抛出该异常, 进程内无法恢复
    /// <para></para>
    /// 这是刻意的 fail-fast 设计: 该方法失败说明用户的环境变量设置不正确或者程序没有足够的权限访问文件系统等等,
    /// 这些情况都无法在进程内恢复并且不是程序自身的问题, 应该由用户自行解决后重启程序
    /// <para></para>
    /// 本程序仅在 <see cref="UnhandledExceptionHelper"/> 中记录未处理异常日志, 以便用户可以查看异常信息
    /// </para></remarks>
    static FileSystem()
    {
        Comparer = OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

        var rootDir = Environment.GetEnvironmentVariable(AppDataRootDirVariable);
        if (string.IsNullOrWhiteSpace(rootDir))
        {
            rootDir = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.ApplicationData,
                    Environment.SpecialFolderOption.Create
                ), nameof(ModAtlas)
            );
        }

        AppDataRootDirectory = Directory.CreateDirectory(rootDir);
        Datas = AppDataRootDirectory.CreateSubdirectory(nameof(Datas));
        Logs = AppDataRootDirectory.CreateSubdirectory(nameof(Logs));
        Settings = AppDataRootDirectory.CreateSubdirectory(nameof(Settings));

        JsonSerializerOptions = new()
        {
            WriteIndented = true,
            AllowTrailingCommas = true,
            ReadCommentHandling = JsonCommentHandling.Skip
        };
    }
}
