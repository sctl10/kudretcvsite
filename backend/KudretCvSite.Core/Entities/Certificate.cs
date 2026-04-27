namespace KudretCvSite.Core.Entities;

public class Certificate : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public string? ImageUrl { get; set; }
    public string? PdfUrl { get; set; }
}
