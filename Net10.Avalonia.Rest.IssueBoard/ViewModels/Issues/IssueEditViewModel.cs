using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Net10.Avalonia.Rest.IssueBoard.Helpers;
using Net10.Avalonia.Rest.IssueBoard.ViewModels;
using Shared.Rest.IssueBoard.Dtos;
using Shared.Rest.IssueBoard.Enums;

namespace Net10.Avalonia.Rest.IssueBoard.ViewModels.Issues;

public partial class IssueEditViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;
    private readonly IssueDto _original;

    public string AuthorName => _original.AuthorName;
    public string CreatedAt => _original.CreatedAt.ToString("yyyy/MM/dd HH:mm:ss");

    [ObservableProperty]
    private string? _category;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TitleError))]
    private string _title = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DescriptionError))]
    private string _description = string.Empty;

    [ObservableProperty]
    private IssueStatus _selectedStatus;

    [ObservableProperty]
    private string? _resolution;

    [ObservableProperty]
    private string? _resolverName;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private bool _isBusy;

    public IEnumerable<IssueStatus> AllStatuses => StatusHelper.AllStatuses;
    public Func<IssueStatus, string> StatusDisplayName => StatusHelper.ToDisplayName;

    public string? TitleError => string.IsNullOrWhiteSpace(Title) ? "課題タイトルは必須です" : null;
    public string? DescriptionError => string.IsNullOrWhiteSpace(Description) ? "課題の文面は必須です" : null;

    public IssueEditViewModel(MainWindowViewModel main, IssueDto dto)
    {
        _main = main;
        _original = dto;
        Category = dto.Category;
        Title = dto.Title;
        Description = dto.Description;
        SelectedStatus = dto.Status;
        Resolution = dto.Resolution;
        ResolverName = dto.ResolverName;
    }

    [RelayCommand]
    private async Task UpdateAsync()
    {
        if (TitleError is not null || DescriptionError is not null)
        {
            ErrorMessage = "入力内容に誤りがあります。";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var dto = new UpdateIssueDto
            {
                Category = Category,
                Title = Title,
                Description = Description,
                Status = SelectedStatus,
                Resolution = Resolution,
                ResolverName = ResolverName
            };
            var updated = await MainWindowViewModel.ApiService.UpdateAsync(_original.Id, dto);
            if (updated is not null)
                _main.NavigateTo(new IssueDetailViewModel(_main, updated));
        }
        catch (Exception ex)
        {
            ErrorMessage = $"更新に失敗しました: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void Back()
    {
        _main.NavigateTo(new IssueDetailViewModel(_main, _original));
    }
}
