using Avalonia.Controls;
using Avalonia.Controls.Templates;
using System;

namespace ModAtlas.App.Shared;

/// <summary>
/// 视图定位器类
/// </summary>
public sealed class ViewLocator : IDataTemplate
{
    /// <summary>
    /// 视图后缀
    /// </summary>
    private const string ViewSuffix = "View";

    /// <summary>
    /// 视图模型后缀
    /// </summary>
    private const string ViewModelSuffix = $"{ViewSuffix}Model";

    /// <inheritdoc/>
    public Control? Build(object? data)
    {
        if (data?.GetType().FullName is not string viewTypeName) { return null; }

        var viewType = Type.GetType(viewTypeName.Replace(ViewModelSuffix, ViewSuffix));
        return typeof(Control).IsAssignableFrom(viewType)
            ? (Control?)Activator.CreateInstance(viewType)
            : new TextBlock { Text = $"未找到视图: {viewTypeName}" };
    }

    /// <inheritdoc/>
    public bool Match(object? data)
    {
        return data?.GetType().Name.EndsWith(ViewModelSuffix, StringComparison.Ordinal) is true;
    }
}
