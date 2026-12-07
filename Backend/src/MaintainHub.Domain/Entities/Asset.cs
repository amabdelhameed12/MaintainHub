using MaintainHub.Domain.Common;
using MaintainHub.Domain.Enums;

namespace MaintainHub.Domain.Entities;

public class Asset : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Manufacturer { get; set; }
    public string? ModelNumber { get; set; }
    public string? SerialNumber { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public AssetStatus Status { get; set; } = AssetStatus.Operational;

    // Public, unguessable token encoded into the asset's QR code. The internal
    // numeric Id is never exposed on the printed tag.
    public Guid QrToken { get; set; } = Guid.NewGuid();

    public int LocationId { get; set; }
    public Location Location { get; set; } = null!;

    public int AssetCategoryId { get; set; }
    public AssetCategory AssetCategory { get; set; } = null!;

    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
    public ICollection<PmSchedule> PmSchedules { get; set; } = new List<PmSchedule>();

    public void MarkUnderMaintenance() => Status = AssetStatus.UnderMaintenance;

    public void MarkOperational() => Status = AssetStatus.Operational;

    public void MarkOutOfService() => Status = AssetStatus.OutOfService;

    public void Retire() => Status = AssetStatus.Retired;
}
