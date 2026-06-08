namespace HealthcareApp.Domain.Common;

public abstract class AuditEntity : BaseEntity
{
    public string CreatedBy { get; set; } = string.Empty;
    public string? UpdatedBy { get; set; }
}

