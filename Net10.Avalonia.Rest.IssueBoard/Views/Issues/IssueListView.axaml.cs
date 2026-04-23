using Avalonia.Controls;
using Avalonia.Input;
using Net10.Avalonia.Rest.IssueBoard.ViewModels.Issues;

namespace Net10.Avalonia.Rest.IssueBoard.Views.Issues;

public partial class IssueListView : UserControl
{
    public IssueListView()
    {
        InitializeComponent();
    }

    private void IssueGrid_DoubleTapped(object? sender, TappedEventArgs e)
    {
        var grid = this.FindControl<DataGrid>("IssueGrid");
        if (DataContext is IssueListViewModel vm && grid?.SelectedItem is IssueListItem item)
        {
            vm.SelectIssueCommand.Execute(item);
        }
    }
}
