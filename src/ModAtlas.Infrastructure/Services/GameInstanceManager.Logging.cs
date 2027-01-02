using Microsoft.Extensions.Logging;
using System;

namespace ModAtlas.Infrastructure.Services;

#pragma warning disable IDE0040 // 添加可访问性修饰符
partial class GameInstanceManager
#pragma warning restore IDE0040 // 添加可访问性修饰符
{
    /// <summary>
    /// 记录加载存储游戏实例列表完成的日志
    /// </summary>
    /// <param name="failedCount">加载失败的游戏实例数量</param>
    [LoggerMessage(
        EventId = 0,
        EventName = "LoadGameInstancesFileCompleted",
        Level = LogLevel.Debug,
        Message = "Completed loading game instances from file with {FailedCount} failed"
    )]
    private partial void LogLoadGameInstancesFileCompleted(int failedCount);

    /// <summary>
    /// 记录存储游戏实例列表的 JSON 文件加载失败的日志
    /// </summary>
    /// <param name="ex">异常对象</param>
    [LoggerMessage(
        EventId = 1,
        EventName = "LoadGameInstancesFileFailed",
        Level = LogLevel.Warning,
        Message = "Failed to load game instances from file"
    )]
    private partial void LogLoadGameInstancesFileFailed(Exception ex);

    /// <summary>
    /// 记录成功加载指定路径的游戏实例的日志
    /// </summary>
    /// <param name="path">游戏实例的路径</param>
    [LoggerMessage(
        EventId = 2,
        EventName = "LoadGameInstanceSucceeded",
        Level = LogLevel.Information,
        Message = "Successfully loaded game instance from path '{Path}'"
    )]
    private partial void LogLoadGameInstanceSucceeded(string path);

    /// <summary>
    /// 记录加载指定路径的游戏实例失败的日志
    /// </summary>
    /// <param name="path">游戏实例的路径</param>
    /// <param name="ex">异常对象</param>
    [LoggerMessage(
        EventId = 3,
        EventName = "LoadGameInstanceFailed",
        Level = LogLevel.Warning,
        Message = "Failed to load game instance from path '{Path}'"
    )]
    private partial void LogLoadGameInstanceFailed(string path, Exception ex);

    /// <summary>
    /// 记录成功保存游戏实例列表到 JSON 文件的日志
    /// </summary>
    [LoggerMessage(
        EventId = 4,
        EventName = "SaveGameInstancesFileSucceeded",
        Level = LogLevel.Information,
        Message = "Successfully saved game instances to file"
    )]
    private partial void LogSaveGameInstancesFileSucceeded();

    /// <summary>
    /// 记录保存游戏实例列表到 JSON 文件失败的日志
    /// </summary>
    /// <param name="ex">异常对象</param>
    [LoggerMessage(
        EventId = 5,
        EventName = "SaveGameInstancesFileFailed",
        Level = LogLevel.Warning,
        Message = "Failed to save game instances to file"
    )]
    private partial void LogSaveGameInstancesFileFailed(Exception ex);

    /// <summary>
    /// 记录扫描指定路径完成的日志
    /// </summary>
    /// <param name="path">扫描的路径</param>
    /// <param name="loadedCount">扫描后成功加载的游戏实例数量</param>
    /// <param name="unsupportedCount">扫描到的不支持的游戏实例数量</param>
    [LoggerMessage(
        EventId = 6,
        EventName = "ScanGameInstancesCompleted",
        Level = LogLevel.Debug,
        Message = "Completed scanning game instances in path '{Path}' with {LoadedCount} loaded and {UnsupportedCount} unsupported"
    )]
    private partial void LogScanGameInstancesCompleted(string path, int loadedCount, int unsupportedCount);

    /// <summary>
    /// 记录扫描指定路径失败的日志
    /// </summary>
    /// <param name="path">扫描的路径</param>
    /// <param name="ex">异常对象</param>
    [LoggerMessage(
        EventId = 7,
        EventName = "ScanGameInstancesFailed",
        Level = LogLevel.Warning,
        Message = "Failed to scan game instances in path '{Path}'"
    )]
    private partial void LogScanGameInstancesFailed(string path, Exception ex);

    /// <summary>
    /// 记录成功删除指定路径的游戏实例的日志
    /// </summary>
    /// <param name="path">游戏实例的路径</param>
    /// <param name="name">游戏实例的名称</param>
    [LoggerMessage(
        EventId = 8,
        EventName = "RemoveGameInstanceSucceeded",
        Level = LogLevel.Information,
        Message = "Successfully removed game instance from path '{Path}' with name '{Name}'"
    )]
    private partial void LogRemoveGameInstanceSucceeded(string path, string name);

    /// <summary>
    /// 记录清空游戏实例列表的日志
    /// </summary>
    [LoggerMessage(
        EventId = 9,
        EventName = "ClearGameInstances",
        Level = LogLevel.Information,
        Message = "Cleared all game instances"
    )]
    private partial void LogClearGameInstances();
}
