using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Net10.Avalonia.Rest.IssueBoard.Helpers;
using Net10.Avalonia.Rest.IssueBoard.ViewModels;
using Shared.Rest.IssueBoard.Dtos;

namespace Net10.Avalonia.Rest.IssueBoard.ViewModels.Issues;

public partial class IssueDetailViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;

    public IssueDto Dto { get; }

    public string AuthorName => Dto.AuthorName;
    public string CreatedAt => Dto.CreatedAt.ToString("yyyy/MM/dd HH:mm:ss");
    public string Category => string.IsNullOrEmpty(Dto.Category) ? "-" : Dto.Category;
    public string Title => Dto.Title;
    public string Description => Dto.Description;
    public string Status => StatusHelper.ToDisplayName(Dto.Status);
    public string Resolution => Dto.Resolution ?? string.Empty;
    public string ResolverName => Dto.ResolverName ?? string.Empty;
    public string ResolvedAt => Dto.ResolvedAt?.ToString("yyyy/MM/dd HH:mm:ss") ?? string.Empty;

    public IssueDetailViewModel(MainWindowViewModel main, IssueDto dto)
    {
        _main = main;
        Dto = dto;
    }

    [RelayCommand]
    private void Edit()
    {
        _main.NavigateTo(new IssueEditViewModel(_main, Dto));
    }

    [RelayCommand]
    private void Delete()
    {
        _main.NavigateTo(new IssueDeleteViewModel(_main, Dto));
    }

    [RelayCommand]
    private void Back()
    {
        _main.NavigateTo(new IssueListViewModel(_main));
    }
}
