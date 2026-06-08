using MediatR;
using HealthcareApp.Application.DTOs.Appointment;
using HealthcareApp.Domain.Enums;
using HealthcareApp.Infrastructure.Persistence;
using HealthcareApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthcareApp.Application.Features.Appointments.Commands;

// Commands
public class CreateAppointmentCommand : IRequest<AppointmentDto>
{
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public DateTime AppointmentDateTime { get; set; }
    public string? ReasonForVisit { get; set; }
}

public class UpdateAppointmentStatusCommand : IRequest<AppointmentDto>
{
    public Guid AppointmentId { get; set; }
    public AppointmentStatus Status { get; set; }
}

public class CancelAppointmentCommand : IRequest<bool>
{
    public Guid AppointmentId { get; set; }
}

// Queries
public class GetAppointmentByIdQuery : IRequest<AppointmentDto?>
{
    public Guid AppointmentId { get; set; }
}

public class GetPatientAppointmentsQuery : IRequest<List<AppointmentDto>>
{
    public Guid PatientId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class GetDoctorAppointmentsQuery : IRequest<List<AppointmentDto>>
{
    public Guid DoctorId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

// Handlers
public class CreateAppointmentCommandHandler : IRequestHandler<CreateAppointmentCommand, AppointmentDto>
{
    private readonly ApplicationDbContext _dbContext;

    public CreateAppointmentCommandHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<AppointmentDto> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
    {
        // Check if appointment slot is available
        var existingAppointment = await _dbContext.Appointments
            .FirstOrDefaultAsync(a =>
                a.DoctorId == request.DoctorId &&
                a.AppointmentDateTime == request.AppointmentDateTime &&
                a.Status != AppointmentStatus.Cancelled &&
                !a.IsDeleted,
                cancellationToken);

        if (existingAppointment != null)
            throw new InvalidOperationException("Time slot already booked");

        var appointment = new Appointment
        {
            PatientId = request.PatientId,
            DoctorId = request.DoctorId,
            AppointmentDateTime = request.AppointmentDateTime,
            DurationMinutes = 30,
            Status = AppointmentStatus.Pending,
            ReasonForVisit = request.ReasonForVisit,
            CreatedBy = request.PatientId.ToString()
        };

        _dbContext.Appointments.Add(appointment);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToDto(appointment);
    }

    private static AppointmentDto MapToDto(Appointment appointment)
    {
        return new AppointmentDto
        {
            Id = appointment.Id,
            PatientId = appointment.PatientId,
            DoctorId = appointment.DoctorId,
            AppointmentDateTime = appointment.AppointmentDateTime,
            DurationMinutes = appointment.DurationMinutes,
            Status = appointment.Status.ToString(),
            ReasonForVisit = appointment.ReasonForVisit,
            Notes = appointment.Notes
        };
    }
}

public class UpdateAppointmentStatusCommandHandler : IRequestHandler<UpdateAppointmentStatusCommand, AppointmentDto>
{
    private readonly ApplicationDbContext _dbContext;

    public UpdateAppointmentStatusCommandHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<AppointmentDto> Handle(UpdateAppointmentStatusCommand request, CancellationToken cancellationToken)
    {
        var appointment = await _dbContext.Appointments
            .FirstOrDefaultAsync(a => a.Id == request.AppointmentId && !a.IsDeleted, cancellationToken)
            ?? throw new InvalidOperationException("Appointment not found");

        appointment.Status = request.Status;
        appointment.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToDto(appointment);
    }

    private static AppointmentDto MapToDto(Appointment appointment)
    {
        return new AppointmentDto
        {
            Id = appointment.Id,
            PatientId = appointment.PatientId,
            DoctorId = appointment.DoctorId,
            AppointmentDateTime = appointment.AppointmentDateTime,
            DurationMinutes = appointment.DurationMinutes,
            Status = appointment.Status.ToString(),
            ReasonForVisit = appointment.ReasonForVisit,
            Notes = appointment.Notes
        };
    }
}

public class CancelAppointmentCommandHandler : IRequestHandler<CancelAppointmentCommand, bool>
{
    private readonly ApplicationDbContext _dbContext;

    public CancelAppointmentCommandHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
    {
        var appointment = await _dbContext.Appointments
            .FirstOrDefaultAsync(a => a.Id == request.AppointmentId && !a.IsDeleted, cancellationToken)
            ?? throw new InvalidOperationException("Appointment not found");

        appointment.Status = AppointmentStatus.Cancelled;
        appointment.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}

public class GetAppointmentByIdQueryHandler : IRequestHandler<GetAppointmentByIdQuery, AppointmentDto?>
{
    private readonly ApplicationDbContext _dbContext;

    public GetAppointmentByIdQueryHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<AppointmentDto?> Handle(GetAppointmentByIdQuery request, CancellationToken cancellationToken)
    {
        var appointment = await _dbContext.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .FirstOrDefaultAsync(a => a.Id == request.AppointmentId && !a.IsDeleted, cancellationToken);

        if (appointment == null)
            return null;

        return new AppointmentDto
        {
            Id = appointment.Id,
            PatientId = appointment.PatientId,
            DoctorId = appointment.DoctorId,
            AppointmentDateTime = appointment.AppointmentDateTime,
            DurationMinutes = appointment.DurationMinutes,
            Status = appointment.Status.ToString(),
            ReasonForVisit = appointment.ReasonForVisit,
            Notes = appointment.Notes,
            PatientName = $"{appointment.Patient?.User?.FirstName} {appointment.Patient?.User?.LastName}",
            DoctorName = $"{appointment.Doctor?.User?.FirstName} {appointment.Doctor?.User?.LastName}"
        };
    }
}

public class GetPatientAppointmentsQueryHandler : IRequestHandler<GetPatientAppointmentsQuery, List<AppointmentDto>>
{
    private readonly ApplicationDbContext _dbContext;

    public GetPatientAppointmentsQueryHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<AppointmentDto>> Handle(GetPatientAppointmentsQuery request, CancellationToken cancellationToken)
    {
        var appointments = await _dbContext.Appointments
            .Where(a => a.PatientId == request.PatientId && !a.IsDeleted)
            .Include(a => a.Doctor)
            .OrderByDescending(a => a.AppointmentDateTime)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return appointments.Select(a => new AppointmentDto
        {
            Id = a.Id,
            PatientId = a.PatientId,
            DoctorId = a.DoctorId,
            AppointmentDateTime = a.AppointmentDateTime,
            DurationMinutes = a.DurationMinutes,
            Status = a.Status.ToString(),
            ReasonForVisit = a.ReasonForVisit,
            DoctorName = $"{a.Doctor?.User?.FirstName} {a.Doctor?.User?.LastName}"
        }).ToList();
    }
}

public class GetDoctorAppointmentsQueryHandler : IRequestHandler<GetDoctorAppointmentsQuery, List<AppointmentDto>>
{
    private readonly ApplicationDbContext _dbContext;

    public GetDoctorAppointmentsQueryHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<AppointmentDto>> Handle(GetDoctorAppointmentsQuery request, CancellationToken cancellationToken)
    {
        var appointments = await _dbContext.Appointments
            .Where(a => a.DoctorId == request.DoctorId && !a.IsDeleted)
            .Include(a => a.Patient)
            .OrderByDescending(a => a.AppointmentDateTime)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return appointments.Select(a => new AppointmentDto
        {
            Id = a.Id,
            PatientId = a.PatientId,
            DoctorId = a.DoctorId,
            AppointmentDateTime = a.AppointmentDateTime,
            DurationMinutes = a.DurationMinutes,
            Status = a.Status.ToString(),
            ReasonForVisit = a.ReasonForVisit,
            PatientName = $"{a.Patient?.User?.FirstName} {a.Patient?.User?.LastName}"
        }).ToList();
    }
}

