using CommunityToolkit.Mvvm.ComponentModel;
using Net10.Avalonia.Rest.IssueBoard.Services;
using Net10.Avalonia.Rest.IssueBoard.ViewModels.Issues;

namespace Net10.Avalonia.Rest.IssueBoard.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public static IssueApiService ApiService { get; } = new();
    public static LocalSettingsService Settings { get; } = new();

    [ObservableProperty]
    private ViewModelBase _currentPage = null!;

    public MainWindowViewModel()
    {
        NavigateTo(new IssueListViewModel(this));
    }

    public void NavigateTo(ViewModelBase vm)
    {
        CurrentPage = vm;
    }
}
