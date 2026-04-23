using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Net10.Avalonia.Rest.IssueBoard.Helpers;
using Net10.Avalonia.Rest.IssueBoard.ViewModels;
using Shared.Rest.IssueBoard.Dtos;

namespace Net10.Avalonia.Rest.IssueBoard.ViewModels.Issues;

public partial class IssueDeleteViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;

    public IssueDto Dto { get; }

    public string AuthorName => Dto.AuthorName;
    public string CreatedAt => Dto.CreatedAt.ToString("yyyy/MM/dd HH:mm:ss");
    public string Category => Dto.Category ?? string.Empty;
    public string Title => Dto.Title;
    public string Description => Dto.Description;
    public string Status => StatusHelper.ToDisplayName(Dto.Status);
    public string Resolution => Dto.Resolution ?? string.Empty;
    public string ResolverName => Dto.ResolverName ?? string.Empty;
    public string ResolvedAt => Dto.ResolvedAt?.ToString("yyyy/MM/dd HH:mm:ss") ?? string.Empty;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private bool _isBusy;

    public IssueDeleteViewModel(MainWindowViewModel main, IssueDto dto)
    {
        _main = main;
        Dto = dto;
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            await MainWindowViewModel.ApiService.DeleteAsync(Dto.Id);
            _main.NavigateTo(new IssueListViewModel(_main));
        }
        catch (Exception ex)
        {
            ErrorMessage = $"削除に失敗しました: {ex.Message}";
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void Back()
    {
        _main.NavigateTo(new IssueDetailViewModel(_main, Dto));
    }
}
