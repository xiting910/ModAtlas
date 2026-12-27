using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace ModAtlas.App.Models;

/// <summary>
/// 可逆的可观察集合, 支持在集合中反转元素顺序
/// </summary>
/// <typeparam name="T">集合元素类型</typeparam>
public sealed class ReversibleObservableCollection<T> : ObservableCollection<T>
{
    /// <summary>
    /// 反转集合中元素的顺序
    /// </summary>
    public void Reverse()
    {
        var items = Items;
        for (int left = 0, right = items.Count - 1; left < right; left++, right--)
        {
            (items[left], items[right]) = (items[right], items[left]);
        }

        OnPropertyChanged(new("Item[]"));
        OnCollectionChanged(new(NotifyCollectionChangedAction.Reset));
    }
}
