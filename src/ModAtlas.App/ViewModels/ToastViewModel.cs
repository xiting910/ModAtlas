using Avalonia.Layout;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;
using ModAtlas.App.Models;
using System;
using System.Collections.Specialized;

namespace ModAtlas.App.ViewModels;

/// <summary>
/// 提示条目视图模型
/// </summary>
public sealed partial class ToastViewModel : ObservableObject
{
    /// <summary>
    /// 进度条刷新间隔(毫秒)
    /// </summary>
    private const int RefreshInterval = 50;

    /// <summary>
    /// 日志记录器
    /// </summary>
    private readonly ILogger<ToastViewModel> _logger;

    /// <summary>
    /// 应用程序配置, 每次显示时读取提示时长与最大条数
    /// </summary>
    private readonly AppOptions _appOptions;

    /// <summary>
    /// 进度条刷新计时器, 驱动所有条目的剩余时间扣减与进度条更新, 集合为空时停止
    /// </summary>
    internal readonly DispatcherTimer refreshTimer;

    /// <summary>
    /// 当前显示中的提示条目集合, 按位置从上到下排列
    /// </summary>
    public ReversibleObservableCollection<Toast> Toasts { get; } = [];

    /// <summary>
    /// 是否存在显示的提示条目, 供视图控制显隐
    /// </summary>
    [ObservableProperty]
    public partial bool HasToasts { get; set; }

    /// <summary>
    /// 当前 <see cref="Toast"/> 是否在屏幕上方显示
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(VerticalAlignment))]
    public partial bool IsTop { get; set; }

    /// <summary>
    /// 当前 <see cref="Toast"/> 水平位置, 供视图绑定
    /// </summary>
    [ObservableProperty]
    public partial HorizontalAlignment HorizontalAlignment { get; set; }

    /// <summary>
    /// 当前 <see cref="Toast"/> 垂直位置, 供视图绑定
    /// </summary>
    public VerticalAlignment VerticalAlignment => IsTop ? VerticalAlignment.Top : VerticalAlignment.Bottom;

    /// <summary>
    /// 构造函数, 注入日志记录器与 UI 配置
    /// </summary>
    /// <param name="logger">日志记录器</param>
    /// <param name="appOptions">应用程序配置</param>
    public ToastViewModel(ILogger<ToastViewModel> logger, AppOptions appOptions)
    {
        _logger = logger;
        _appOptions = appOptions;
        refreshTimer = new(
            TimeSpan.FromMilliseconds(RefreshInterval),
            DispatcherPriority.Normal,
            OnRefreshTimerTick
        );

        _appOptions.PropertyChanged += OnAppOptionsPropertyChanged;
        Toasts.CollectionChanged += OnItemsCollectionChanged;

        UpdatePosition();
    }

    /// <summary>
    /// 显示提示, 满员时顶掉最早的一条, 并启动计时器驱动进度条扣减
    /// </summary>
    /// <param name="message">提示文本</param>
    /// <param name="clickAction">点击回调</param>
    public void Show(string message, Action? clickAction = null)
    {
        var duration = TimeSpan.FromSeconds(_appOptions.ToastDurationSeconds);
        if (duration <= TimeSpan.Zero) { return; }

        var maxCount = _appOptions.MaxToastCount;
        if (maxCount <= 0) { return; }

        // 缓存当前是否在屏幕上方显示, 避免在移除条目时被修改
        var isTop = IsTop;

        while (Toasts.Count >= maxCount)
        {
            if (isTop)
            {
                Toasts[^1].Dispose();
                Toasts.RemoveAt(Toasts.Count - 1);
            }
            else
            {
                Toasts[0].Dispose();
                Toasts.RemoveAt(0);
            }
        }

        var toast = new Toast(message, isTop, duration, clickAction);
        if (isTop)
        {
            Toasts.Insert(0, toast);
        }
        else
        {
            Toasts.Add(toast);
        }

        Dispatcher.UIThread.Post(() =>
        {
            toast.EnterOffset = 0.0;
            toast.EnterOpacity = 1.0;
        });

        LogToastShown(message);
    }

    /// <summary>
    /// 点击提示时由视图调用, 立即关闭该提示并执行其点击回调
    /// </summary>
    /// <param name="toast">被点击的提示条目</param>
    public void InvokeClick(Toast toast)
    {
        try
        {
            toast.InvokeClick();
        }
        catch (Exception ex) when (ex is not ObjectDisposedException)
        {
            LogToastClickActionException(ex);
        }
        finally
        {
            toast.Dispose();
            _ = Toasts.Remove(toast);
        }
    }

    /// <summary>
    /// 当 <see cref="HasToasts"/> 属性改变时触发, 用于控制计时器的启停
    /// </summary>
    /// <param name="value">新的显隐状态</param>
    partial void OnHasToastsChanged(bool value)
    {
        if (value)
        {
            refreshTimer.Start();
        }
        else
        {
            refreshTimer.Stop();
        }
    }

    /// <summary>
    /// 当 <see cref="IsTop"/> 属性改变时触发, 用于刷新提示条目集合的顺序
    /// </summary>
    /// <param name="value">是否在屏幕上方显示</param>
    partial void OnIsTopChanged(bool value)
    {
        foreach (var toast in Toasts)
        {
            toast.IsPaused = false;
        }

        Toasts.Reverse();
    }

    /// <summary>
    /// 定时刷新所有条目的剩余时间与进度条, 剩余时间耗尽的条目被移除
    /// </summary>
    /// <param name="sender">计时器</param>
    /// <param name="e">计时器事件参数</param>
    internal void OnRefreshTimerTick(object? sender, EventArgs e)
    {
        // 倒序驱动所有条目扣减剩余时间, 避免移除条目时索引错乱
        for (var i = Toasts.Count - 1; i >= 0; i--)
        {
            if (Toasts[i].Tick())
            {
                Toasts[i].Dispose();
                Toasts.RemoveAt(i);
            }
        }
    }

    /// <summary>
    /// 更新位置相关属性
    /// </summary>
    private void UpdatePosition()
    {
        IsTop = _appOptions.ToastPosition switch
        {
            ToastPosition.TopLeft or ToastPosition.TopCenter or ToastPosition.TopRight => true,
            _ => false,
        };

        HorizontalAlignment = _appOptions.ToastPosition switch
        {
            ToastPosition.TopLeft or ToastPosition.BottomLeft => HorizontalAlignment.Left,
            ToastPosition.TopCenter or ToastPosition.BottomCenter => HorizontalAlignment.Center,
            ToastPosition.TopRight or ToastPosition.BottomRight => HorizontalAlignment.Right,
            _ => HorizontalAlignment.Center,
        };
    }

    /// <summary>
    /// 应用程序配置变化时同步位置相关属性, 仅在 <see cref="ToastPosition"/> 属性变化时触发
    /// </summary>
    /// <param name="sender">配置对象</param>
    /// <param name="e">属性变化事件参数</param>
    private void OnAppOptionsPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppOptions.ToastPosition))
        {
            UpdatePosition();
        }
    }

    /// <summary>
    /// 提示条目集合变化时同步显隐状态, 集合为空时停止计时器
    /// </summary>
    /// <param name="sender">集合</param>
    /// <param name="e">集合变化事件参数</param>
    private void OnItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        HasToasts = Toasts.Count > 0;
    }

    /// <summary>
    /// 记录提示显示日志
    /// </summary>
    /// <param name="message">提示文本</param>
    [LoggerMessage(
        EventId = 0,
        EventName = "ToastShown",
        Level = LogLevel.Debug,
        Message = "Toast shown: {Message}"
    )]
    private partial void LogToastShown(string message);

    /// <summary>
    /// 记录执行回调异常日志
    /// </summary>
    /// <param name="ex">异常对象</param>
    [LoggerMessage(
        EventId = 1,
        EventName = "ToastClickActionException",
        Level = LogLevel.Warning,
        Message = "Toast click action threw an exception."
    )]
    private partial void LogToastClickActionException(Exception ex);
}
