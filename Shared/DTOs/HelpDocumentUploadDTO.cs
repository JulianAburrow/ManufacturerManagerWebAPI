namespace Shared.DTOs;

public class HelpDocumentUploadDTO
{
    [Required]
    [StringLength(25)]
    [Display(Name = "Document Category")]
    public string DocumentCategory { get; set; } = string.Empty;

    public string DocumentName { get; set; } = string.Empty;
}