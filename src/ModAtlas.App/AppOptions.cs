using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ModAtlas.App.Models;
using ModAtlas.Infrastructure;
using System;
using System.ComponentModel;
using System.IO;
using System.Text.Json.Nodes;

namespace ModAtlas.App;

/// <summary>
/// 应用程序选项类
/// </summary>
public sealed partial class AppOptions : INotifyPropertyChanged
{
    /// <summary>
    /// 日志记录器
    /// </summary>
    private readonly ILogger<AppOptions> _logger;

    /// <summary>
    /// 主题模式字段
    /// </summary>
    private ThemeMode _themeMode;

    /// <summary>
    /// 主题模式
    /// </summary>
    public ThemeMode ThemeMode
    {
        get => _themeMode;
        set
        {
            if (_themeMode != value)
            {
                LogThemeModeChanged(_themeMode, value);
                _themeMode = value;
                SaveToFile();
                PropertyChanged?.Invoke(this, new(nameof(ThemeMode)));
            }
        }
    }

    /// <summary>
    /// <see cref="Toast"/> 位置字段
    /// </summary>
    private ToastPosition _toastPosition;

    /// <summary>
    /// <see cref="Toast"/> 位置
    /// </summary>
    public ToastPosition ToastPosition
    {
        get => _toastPosition;
        set
        {
            if (_toastPosition != value)
            {
                LogToastPositionChanged(_toastPosition, value);
                _toastPosition = value;
                SaveToFile();
                PropertyChanged?.Invoke(this, new(nameof(ToastPosition)));
            }
        }
    }

    /// <summary>
    /// <see cref="Toast"/> 同时显示的最大条数字段
    /// </summary>
    private int _maxToastCount;

    /// <summary>
    /// <see cref="Toast"/> 同时显示的最大条数
    /// </summary>
    public int MaxToastCount
    {
        get => _maxToastCount;
        set
        {
            if (_maxToastCount != value)
            {
                LogMaxToastCountChanged(_maxToastCount, value);
                _maxToastCount = value;
                SaveToFile();
                PropertyChanged?.Invoke(this, new(nameof(MaxToastCount)));
            }
        }
    }

    /// <summary>
    /// <see cref="Toast"/> 显示时长字段
    /// </summary>
    private double _toastDurationSeconds;

    /// <summary>
    /// <see cref="Toast"/> 显示时长
    /// </summary>
    public double ToastDurationSeconds
    {
        get => _toastDurationSeconds;
        set
        {
            if (_toastDurationSeconds != value)
            {
                LogToastDurationSecondsChanged(_toastDurationSeconds, value);
                _toastDurationSeconds = value;
                SaveToFile();
                PropertyChanged?.Invoke(this, new(nameof(ToastDurationSeconds)));
            }
        }
    }

    /// <inheritdoc/>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// 构造函数, 注入日志记录器和配置对象, 并从配置中读取选项
    /// </summary>
    /// <param name="logger">日志记录器</param>
    /// <param name="configuration">应用程序配置对象</param>
    public AppOptions(ILogger<AppOptions> logger, IConfiguration configuration)
    {
        _logger = logger;

        var section = configuration.GetSection(nameof(AppOptions));

        const ThemeMode DefaultThemeMode = ThemeMode.System;
        _themeMode = Enum.TryParse(section[nameof(ThemeMode)], out ThemeMode theme) ? theme : DefaultThemeMode;

        const ToastPosition DefaultToastPosition = ToastPosition.BottomRight;
        _toastPosition = Enum.TryParse(section[nameof(ToastPosition)], out ToastPosition toastPosition)
            ? toastPosition
            : DefaultToastPosition;

        const int DefaultMaxToastCount = 3, MaxMaxToastCount = 5;
        _maxToastCount = int.TryParse(section[nameof(MaxToastCount)], out var maxToastCount)
            ? Math.Clamp(maxToastCount, 0, MaxMaxToastCount)
            : DefaultMaxToastCount;

        const double DefaultToastDurationSeconds = 5.0, MaxToastDurationSeconds = 10.0;
        _toastDurationSeconds = double.TryParse(section[nameof(ToastDurationSeconds)], out var seconds)
            ? Math.Clamp(seconds, 0, MaxToastDurationSeconds)
            : DefaultToastDurationSeconds;

        LogInitialized(_themeMode);
    }

    /// <summary>
    /// 将当前配置保存到文件
    /// </summary>
    private void SaveToFile()
    {
        const string AppSettingsFileName = $"AppSettings{FileSystem.JsonFileSuffix}";
        var content = new JsonObject
        {
            [nameof(AppOptions)] = new JsonObject
            {
                [nameof(ThemeMode)] = _themeMode.ToString(),
                [nameof(ToastPosition)] = _toastPosition.ToString(),
                [nameof(MaxToastCount)] = _maxToastCount,
                [nameof(ToastDurationSeconds)] = _toastDurationSeconds
            }
        }.ToJsonString(FileSystem.JsonSerializerOptions);

        try
        {
            if (!FileSystem.Settings.Exists)
            {
                FileSystem.Settings.Create();
            }

            File.WriteAllText(Path.Combine(FileSystem.Settings.FullName, AppSettingsFileName), content);
            LogSavedToFile();
        }
        catch (Exception ex)
        {
            LogSaveToFileFailed(ex);
        }
    }

    /// <summary>
    /// 记录初始化完成的日志
    /// </summary>
    /// <param name="themeMode">主题模式</param>
    [LoggerMessage(
        EventId = 1,
        EventName = "Initialized",
        Level = LogLevel.Information,
        Message = "Initialized from configuration: ThemeMode={ThemeMode}"
    )]
    private partial void LogInitialized(ThemeMode themeMode);

    /// <summary>
    /// 记录保存选项到文件的日志
    /// </summary>
    [LoggerMessage(
        EventId = 2,
        EventName = "SavedToFile",
        Level = LogLevel.Debug,
        Message = "Saved to file"
    )]
    private partial void LogSavedToFile();

    /// <summary>
    /// 记录保存选项到文件时失败的日志
    /// </summary>
    /// <param name="exception">异常对象</param>
    [LoggerMessage(
        EventId = 3,
        EventName = "SaveToFileFailed",
        Level = LogLevel.Warning,
        Message = "Failed to save to file"
    )]
    private partial void LogSaveToFileFailed(Exception exception);

    /// <summary>
    /// 记录 <see cref="ThemeMode"/> 更改的日志
    /// </summary>
    /// <param name="previousValue">更改前的值</param>
    /// <param name="newValue">更改后的值</param>
    [LoggerMessage(
        EventId = 4,
        EventName = "ThemeModeChanged",
        Level = LogLevel.Information,
        Message = "Theme mode changed from {PreviousValue} to {NewValue}"
    )]
    private partial void LogThemeModeChanged(ThemeMode previousValue, ThemeMode newValue);

    /// <summary>
    /// 记录 <see cref="ToastPosition"/> 更改的日志
    /// </summary>
    /// <param name="previousValue">更改前的值</param>
    /// <param name="newValue">更改后的值</param>
    [LoggerMessage(
        EventId = 5,
        EventName = "ToastPositionChanged",
        Level = LogLevel.Information,
        Message = "Toast position changed from {PreviousValue} to {NewValue}"
    )]
    private partial void LogToastPositionChanged(ToastPosition previousValue, ToastPosition newValue);

    /// <summary>
    /// 记录 <see cref="MaxToastCount"/> 更改的日志
    /// </summary>
    /// <param name="previousValue">更改前的值</param>
    /// <param name="newValue">更改后的值</param>
    [LoggerMessage(
        EventId = 6,
        EventName = "MaxToastCountChanged",
        Level = LogLevel.Information,
        Message = "Max toast count changed from {PreviousValue} to {NewValue}"
    )]
    private partial void LogMaxToastCountChanged(int previousValue, int newValue);

    /// <summary>
    /// 记录 <see cref="ToastDurationSeconds"/> 更改的日志
    /// </summary>
    /// <param name="previousValue">更改前的值</param>
    /// <param name="newValue">更改后的值</param>
    [LoggerMessage(
        EventId = 7,
        EventName = "ToastDurationSecondsChanged",
        Level = LogLevel.Information,
        Message = "Toast duration seconds changed from {PreviousValue} to {NewValue}"
    )]
    private partial void LogToastDurationSecondsChanged(double previousValue, double newValue);
}
