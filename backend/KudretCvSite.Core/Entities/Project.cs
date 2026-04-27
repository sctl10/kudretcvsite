namespace KudretCvSite.Core.Entities;

public class Project : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public string? DemoUrl { get; set; }
    public string? GithubUrl { get; set; }
    public int DisplayOrder { get; set; }
    
    // Comma separated tags e.g. "React, .NET, Redis"
    public string Tags { get; set; } = string.Empty; 

    public ICollection<ProjectImage> Images { get; set; } = new List<ProjectImage>();
}
