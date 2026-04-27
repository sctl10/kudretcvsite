namespace KudretCvSite.Core.Entities;

public class Skill : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; // e.g., Frontend, Backend, Database
    public int Percentage { get; set; }
    public int DisplayOrder { get; set; }
    public string? IconUrl { get; set; }
}
