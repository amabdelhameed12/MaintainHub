using MaintainHub.Domain.Common;

namespace MaintainHub.Domain.Entities;

public class AssetCategory : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
}
