using Base.Domain.Common;

namespace Base.Domain.Entities.Lookup;

public class DocumentType : BaseLookupEntity
{
    public int DocumentTypeId { get; set; }
    public bool IsRequired { get; set; } = false;
}
