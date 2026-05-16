using Base.Domain.Common;

namespace Base.Domain.Entities.Lookup;

public class City : AuditableEntity
{
    public int CityId { get; set; }
    public int CountryId { get; set; }
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
}
