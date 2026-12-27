using System;
using System.IO;
using System.Threading;

namespace ModAtlas.Infrastructure;

/// <summary>
/// 未处理异常帮助类
/// </summary>
public static class UnhandledExceptionHelper
{
    /// <summary>
    /// 未处理异常日志文件名
    /// </summary>
    private const string UnhandledExceptionLogFileName = "UnhandledException.txt";

    /// <summary>
    /// 锁对象
    /// </summary>
    private static readonly Lock _lock = new();

    /// <summary>
    /// 获取记录未处理异常的日志文件路径
    /// </summary>
    public static string UnhandledExceptionLogFilePath { get; } = GetUnhandledExceptionLogFilePath();

    /// <summary>
    /// 处理未处理异常
    /// </summary>
    /// <param name="isTerminating">程序是否即将终止</param>
    /// <param name="ex">未处理异常</param>
    public static void HandleException(bool isTerminating, Exception ex)
    {
        try
        {
            lock (_lock)
            {
                File.AppendAllText(
                    UnhandledExceptionLogFilePath,
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} " +
                    (isTerminating ? "[Terminating] " : "[Non-Terminating] ") +
                    ex.ToString() + Environment.NewLine
                );
            }
        }
        catch { /* 忽略写日志时发生的异常 */ }
    }

    /// <summary>
    /// 获取未处理异常日志文件路径
    /// </summary>
    /// <returns>未处理异常日志文件路径</returns>
    private static string GetUnhandledExceptionLogFilePath()
    {
        try
        {
            if (!FileSystem.AppDataRootDirectory.Exists)
            {
                FileSystem.AppDataRootDirectory.Create();
            }

            return Path.Combine(FileSystem.AppDataRootDirectory.FullName, UnhandledExceptionLogFileName);
        }
        catch
        {
            // 如果 FileSystem 异常, 则返回 AppContext.BaseDirectory 下的 UnhandledExceptionLogFileName
            return Path.Combine(AppContext.BaseDirectory, UnhandledExceptionLogFileName);
        }
    }
}
