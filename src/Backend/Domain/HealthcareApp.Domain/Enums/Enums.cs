namespace HealthcareApp.Domain.Enums;

public enum UserRole
{
    Admin,
    Doctor,
    Patient
}

public enum AppointmentStatus
{
    Pending,
    Confirmed,
    Cancelled,
    Completed,
    NoShow
}

public enum PrescriptionStatus
{
    Active,
    Inactive,
    Expired
}

public enum DoctorStatus
{
    Pending,
    Approved,
    Rejected,
    Inactive
}

public enum AttachmentType
{
    MedicalReport,
    Prescription,
    LabResult,
    ImageScan,
    Document
}

