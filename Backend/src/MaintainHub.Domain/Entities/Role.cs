using MaintainHub.Domain.Common;

namespace MaintainHub.Domain.Entities;

public class Role : BaseEntity
{
    public string Name { get; set; } = string.Empty; // Admin, Supervisor, Technician, Requester

    public ICollection<User> Users { get; set; } = new List<User>();
}
