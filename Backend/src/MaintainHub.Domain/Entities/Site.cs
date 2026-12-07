using MaintainHub.Domain.Common;

namespace MaintainHub.Domain.Entities;

public class Site : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }

    public ICollection<Location> Locations { get; set; } = new List<Location>();
}
