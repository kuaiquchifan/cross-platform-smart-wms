using System.Windows.Input;
using Prism.Mvvm;

namespace myclient.Models;

public class MenuItemModel : BindableBase
{
    private bool _isSelected;

    public string Title { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
    public ICommand? NavigateCommand { get; init; }

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }
}