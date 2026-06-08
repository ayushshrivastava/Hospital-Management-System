using HealthcareApp.Domain.Common;
using HealthcareApp.Domain.Enums;

namespace HealthcareApp.Domain.Entities;

public class User : AuditEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsEmailVerified { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation
    public Doctor? Doctor { get; set; }
    public Patient? Patient { get; set; }
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}

public class RefreshToken : BaseEntity
{
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiryDate { get; set; }
    public bool IsRevoked { get; set; }
    
    // Navigation
    public User? User { get; set; }
}

public class Doctor : AuditEntity
{
    public Guid UserId { get; set; }
    public string Specialization { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public DoctorStatus Status { get; set; } = DoctorStatus.Pending;
    public string? Biography { get; set; }
    public int ConsultationFeeMinor { get; set; }
    
    // Navigation
    public User? User { get; set; }
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<AvailabilitySlot> AvailabilitySlots { get; set; } = new List<AvailabilitySlot>();
    public ICollection<VisitReport> VisitReports { get; set; } = new List<VisitReport>();
}

public class Patient : AuditEntity
{
    public Guid UserId { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string BloodType { get; set; } = string.Empty;
    public string? MedicalHistory { get; set; }
    public string? Allergies { get; set; }
    
    // Navigation
    public User? User { get; set; }
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}

public class Appointment : AuditEntity
{
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public DateTime AppointmentDateTime { get; set; }
    public int DurationMinutes { get; set; } = 30;
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
    public string? ReasonForVisit { get; set; }
    public string? Notes { get; set; }
    
    // Navigation
    public Patient? Patient { get; set; }
    public Doctor? Doctor { get; set; }
    public VisitReport? VisitReport { get; set; }
}

public class AvailabilitySlot : AuditEntity
{
    public Guid DoctorId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public bool IsBooked { get; set; }
    
    // Navigation
    public Doctor? Doctor { get; set; }
}

public class MedicalRecord : AuditEntity
{
    public Guid PatientId { get; set; }
    public Guid? DoctorId { get; set; }
    public string Diagnosis { get; set; } = string.Empty;
    public string Treatment { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime RecordDate { get; set; }
    
    // Navigation
    public Patient? Patient { get; set; }
    public Doctor? Doctor { get; set; }
    public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
}

public class VisitReport : AuditEntity
{
    public Guid AppointmentId { get; set; }
    public Guid DoctorId { get; set; }
    public Guid PatientId { get; set; }
    public string Diagnosis { get; set; } = string.Empty;
    public string TreatmentPlan { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime VisitDate { get; set; }
    
    // Navigation
    public Appointment? Appointment { get; set; }
    public Doctor? Doctor { get; set; }
    public Patient? Patient { get; set; }
    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
    public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
}

public class Prescription : AuditEntity
{
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public Guid? VisitReportId { get; set; }
    public string MedicationName { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public PrescriptionStatus Status { get; set; } = PrescriptionStatus.Active;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Instructions { get; set; }
    
    // Navigation
    public Patient? Patient { get; set; }
    public Doctor? Doctor { get; set; }
    public VisitReport? VisitReport { get; set; }
}

public class Attachment : AuditEntity
{
    public Guid MedicalRecordId { get; set; }
    public Guid? VisitReportId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public AttachmentType Type { get; set; }
    public long FileSizeBytes { get; set; }
    public string ContentType { get; set; } = string.Empty;
    
    // Navigation
    public MedicalRecord? MedicalRecord { get; set; }
    public VisitReport? VisitReport { get; set; }
}

