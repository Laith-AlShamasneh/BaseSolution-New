using Base.Domain.Common;

namespace Base.Domain.Entities.Authentication;

public class Person : AuditableEntity
{
    public long PersonId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int GenderId { get; set; }
    public DateTime? BirthDate { get; set; }
    public int? NationalityId { get; set; }
    public string? ProfilePicture { get; set; }
}
