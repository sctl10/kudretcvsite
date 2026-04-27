namespace KudretCvSite.Core.Entities;

public class ProjectImage : BaseEntity
{
    public string ImageUrl { get; set; } = string.Empty;
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
}
