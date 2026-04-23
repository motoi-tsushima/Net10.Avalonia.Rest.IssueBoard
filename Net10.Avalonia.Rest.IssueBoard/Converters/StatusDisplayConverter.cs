using System.Globalization;
using Avalonia.Data.Converters;
using Net10.Avalonia.Rest.IssueBoard.Helpers;
using Shared.Rest.IssueBoard.Enums;

namespace Net10.Avalonia.Rest.IssueBoard.Converters;

public class StatusDisplayConverter : IValueConverter
{
    public static readonly StatusDisplayConverter Instance = new();

    public object? Convert(object? value, global::System.Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is IssueStatus status)
            return StatusHelper.ToDisplayName(status);
        return value?.ToString();
    }

    public object? ConvertBack(object? value, global::System.Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
