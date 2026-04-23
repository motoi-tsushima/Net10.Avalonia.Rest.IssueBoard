using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Net10.Avalonia.Rest.IssueBoard.Helpers;
using Net10.Avalonia.Rest.IssueBoard.ViewModels;
using Shared.Rest.IssueBoard.Dtos;
using Shared.Rest.IssueBoard.Enums;

namespace Net10.Avalonia.Rest.IssueBoard.ViewModels.Issues;

public partial class IssueListViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;

    [ObservableProperty]
    private ObservableCollection<IssueListItem> _issues = new();

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string? _errorMessage;

    public IssueListViewModel(MainWindowViewModel main)
    {
        _main = main;
        _ = LoadAsync();
    }

    public async Task LoadAsync()
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            var list = await MainWindowViewModel.ApiService.GetAllAsync();
            Issues = new ObservableCollection<IssueListItem>(
                (list ?? []).Select(d => new IssueListItem(d)));
        }
        catch (Exception ex)
        {
            ErrorMessage = $"データの読み込みに失敗しました: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void SelectIssue(IssueListItem item)
    {
        _main.NavigateTo(new IssueDetailViewModel(_main, item.Dto));
    }

    [RelayCommand]
    private void Create()
    {
        _main.NavigateTo(new IssueCreateViewModel(_main));
    }

    [RelayCommand]
    private void Exit()
    {
        if (global::Avalonia.Application.Current?.ApplicationLifetime is
            global::Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
            desktop.Shutdown();
        else
            Environment.Exit(0);
    }
}

public class IssueListItem
{
    public IssueDto Dto { get; }
    public string AuthorName => Dto.AuthorName;
    public string CreatedAt => Dto.CreatedAt.ToString("yyyy/MM/dd HH:mm");
    public string? Category => Dto.Category;
    public string Title => Dto.Title;
    public string Status => StatusHelper.ToDisplayName(Dto.Status);
    public string? ResolverName => Dto.ResolverName;
    public string? ResolvedAt => Dto.ResolvedAt?.ToString("yyyy/MM/dd HH:mm");

    public IssueListItem(IssueDto dto) => Dto = dto;
}
