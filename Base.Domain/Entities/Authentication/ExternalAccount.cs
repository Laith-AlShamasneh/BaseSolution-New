using Base.Domain.Common;

namespace Base.Domain.Entities.Authentication;

public class ExternalAccount : AuditableEntity
{
    public long ExternalAccountId { get; set; }
    public long UserId { get; set; }
    public int ProviderTypeId { get; set; }
    public string ProviderKey { get; set; } = string.Empty;
}
