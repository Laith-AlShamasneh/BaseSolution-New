using Base.Domain.Common;

namespace Base.Domain.Entities.Authentication;

public class UserRole : AuditableEntity
{
    public long UserRoleId { get; set; }
    public long UserId { get; set; }
    public long RoleId { get; set; }
}
