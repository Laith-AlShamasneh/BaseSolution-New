using Base.Domain.Common;

namespace Base.Domain.Entities.System;

public class Configuration : AuditableEntity
{
    public int ConfigurationId { get; set; }
    public string ConfigKey { get; set; } = string.Empty;
    public string ConfigValue { get; set; } = string.Empty;
    public string? Description { get; set; }
}
