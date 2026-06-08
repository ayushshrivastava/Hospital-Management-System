namespace HealthcareApp.Application.DTOs.Doctor;

public class DoctorDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Specialization { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Biography { get; set; }
    public int ConsultationFeeMinor { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
}

public class CreateDoctorRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public string? Biography { get; set; }
    public int ConsultationFeeMinor { get; set; }
}

public class UpdateDoctorRequest
{
    public string Specialization { get; set; } = string.Empty;
    public string? Biography { get; set; }
    public int ConsultationFeeMinor { get; set; }
}

public class DoctorAvailabilityDto
{
    public Guid Id { get; set; }
    public Guid DoctorId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public bool IsBooked { get; set; }
}

public class CreateAvailabilitySlotRequest
{
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}

