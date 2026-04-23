using System.ComponentModel.DataAnnotations;
using Shared.Rest.IssueBoard.Enums;

namespace Shared.Rest.IssueBoard.Dtos;

public class CreateIssueDto
{
    [Required]
    [MaxLength(50)]
    public string AuthorName { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? Category { get; set; }

    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;
}
