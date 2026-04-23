using System.Collections.Generic;
using Shared.Rest.IssueBoard.Enums;

namespace Net10.Avalonia.Rest.IssueBoard.Helpers;

public static class StatusHelper
{
    public static string ToDisplayName(IssueStatus status) => status switch
    {
        IssueStatus.NotStarted  => "未着手",
        IssueStatus.InProgress  => "着手中",
        IssueStatus.Failed      => "解決失敗",
        IssueStatus.Unconfirmed => "課題確認不能",
        IssueStatus.Resolved    => "解決済み",
        _ => status.ToString()
    };

    public static IEnumerable<IssueStatus> AllStatuses =>
        Enum.GetValues<IssueStatus>();
}
