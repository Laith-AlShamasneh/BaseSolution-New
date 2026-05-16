using Base.Domain.Common;

namespace Base.Domain.Entities.Lookup;

public class Country : BaseLookupEntity
{
    public int CountryId { get; set; }
    public string? PhoneCode { get; set; }
}
