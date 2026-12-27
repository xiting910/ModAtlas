using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Diagnostics;

namespace ModAtlas.App.Models;

/// <summary>
/// 提示条目类, 用于显示短暂提示
/// </summary>
public sealed partial class Toast : ObservableObject, IDisposable
{
    /// <summary>
    /// 提示文本
    /// </summary>
    [ObservableProperty]
    public partial string Message { get; set; }

    /// <summary>
    /// 入场位移偏移
    /// </summary>
    [ObservableProperty]
    public partial double EnterOffset { get; set; }

    /// <summary>
    /// 入场不透明度
    /// </summary>
    [ObservableProperty]
    public partial double EnterOpacity { get; set; }

    /// <summary>
    /// 剩余显示时间比例, 驱动进度条从满宽缩至零
    /// </summary>
    [ObservableProperty]
    public partial double Progress { get; set; } = 1.0;

    /// <summary>
    /// 是否暂停倒计时, 鼠标悬停时为 <see langword="true"/>, 鼠标离开时为 <see langword="false"/>
    /// </summary>
    [ObservableProperty]
    public partial bool IsPaused { get; set; }

    /// <summary>
    /// 总显示时长, 用于计算剩余时间比例
    /// </summary>
    private readonly TimeSpan _totalDuration;

    /// <summary>
    /// 点击回调, 点击提示时执行
    /// </summary>
    private readonly Action? _clickAction;

    /// <summary>
    /// 高精度计时器, 用于计算实际经过的时间
    /// </summary>
    private readonly Stopwatch _stopwatch;

    /// <summary>
    /// 是否已释放, 避免重复释放
    /// </summary>
    private bool _disposed;

    /// <summary>
    /// 构造一个新的 <see cref="Toast"/> 实例
    /// </summary>
    /// <param name="message">提示文本</param>
    /// <param name="isTop">是否在屏幕上方显示</param>
    /// <param name="duration">显示时长</param>
    /// <param name="clickAction">点击回调</param>
    /// <exception cref="ArgumentOutOfRangeException">显示时长小于等于零</exception>
    public Toast(string message, bool isTop, TimeSpan duration, Action? clickAction = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(duration, TimeSpan.Zero, nameof(duration));

        Message = message;
        EnterOffset = isTop ? -16.0 : 16.0;
        _totalDuration = duration;
        _clickAction = clickAction;
        _stopwatch = Stopwatch.StartNew();
    }

    /// <summary>
    /// 更新剩余时间比例, 并返回是否已超时
    /// </summary>
    /// <returns><see langword="true"/> 表示已超时, <see langword="false"/> 表示仍在显示中</returns>
    /// <exception cref="ObjectDisposedException">对象已释放</exception>
    public bool Tick()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        var newProgress = 1.0 - (_stopwatch.Elapsed / _totalDuration);

        if (newProgress <= 0.0)
        {
            Progress = 0.0;
            return true;
        }
        else
        {
            Progress = newProgress;
            return false;
        }
    }

    /// <summary>
    /// 执行点击回调
    /// </summary>
    /// <remarks>该方法不会处理回调异常, 由调用方自行处理</remarks>
    /// <exception cref="ObjectDisposedException">对象已释放</exception>
    public void InvokeClick()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _clickAction?.Invoke();
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (!_disposed)
        {
            _stopwatch.Stop();
            _stopwatch.Reset();
            _disposed = true;
        }
    }

    /// <summary>
    /// 当 <see cref="IsPaused"/> 属性改变时触发, 用于控制计时器的暂停与恢复
    /// </summary>
    /// <param name="value">新的暂停状态</param>
    partial void OnIsPausedChanged(bool value)
    {
        if (!_disposed)
        {
            if (value)
            {
                _stopwatch.Stop();
            }
            else
            {
                _stopwatch.Start();
            }
        }
    }
}
