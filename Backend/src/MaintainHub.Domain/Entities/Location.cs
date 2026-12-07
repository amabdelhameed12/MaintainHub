using MaintainHub.Domain.Common;

namespace MaintainHub.Domain.Entities;

public class Location : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Floor { get; set; }

    public int SiteId { get; set; }
    public Site Site { get; set; } = null!;

    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
}
