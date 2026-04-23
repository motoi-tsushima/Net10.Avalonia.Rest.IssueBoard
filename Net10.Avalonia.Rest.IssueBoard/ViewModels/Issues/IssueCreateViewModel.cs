using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Net10.Avalonia.Rest.IssueBoard.ViewModels;
using Shared.Rest.IssueBoard.Dtos;

namespace Net10.Avalonia.Rest.IssueBoard.ViewModels.Issues;

public partial class IssueCreateViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AuthorNameError))]
    private string _authorName = string.Empty;

    [ObservableProperty]
    private string? _category;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TitleError))]
    private string _title = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DescriptionError))]
    private string _description = string.Empty;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private bool _isBusy;

    public string? AuthorNameError => string.IsNullOrWhiteSpace(AuthorName) ? "記入者氏名は必須です" : null;
    public string? TitleError => string.IsNullOrWhiteSpace(Title) ? "課題タイトルは必須です" : null;
    public string? DescriptionError => string.IsNullOrWhiteSpace(Description) ? "課題の文面は必須です" : null;

    public IssueCreateViewModel(MainWindowViewModel main)
    {
        _main = main;
        AuthorName = MainWindowViewModel.Settings.Get("AuthorName") ?? string.Empty;
    }

    [RelayCommand]
    private async Task CreateAsync()
    {
        if (AuthorNameError is not null || TitleError is not null || DescriptionError is not null)
        {
            ErrorMessage = "入力内容に誤りがあります。";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var dto = new CreateIssueDto
            {
                AuthorName = AuthorName.Trim(),
                Category = Category,
                Title = Title,
                Description = Description
            };
            await MainWindowViewModel.ApiService.CreateAsync(dto);
            MainWindowViewModel.Settings.Set("AuthorName", AuthorName.Trim());
            _main.NavigateTo(new IssueListViewModel(_main));
        }
        catch (Exception ex)
        {
            ErrorMessage = $"登録に失敗しました: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void Back()
    {
        _main.NavigateTo(new IssueListViewModel(_main));
    }
}
