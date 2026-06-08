using HealthcareApp.Application.DTOs.Appointment;
using HealthcareApp.Application.Features.Appointments.Commands;
using HealthcareApp.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HealthcareApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AppointmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<AppointmentDto>> CreateAppointment([FromBody] CreateAppointmentRequest request)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "");
        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "";

        if (role != "Patient")
            return Forbid();

        var command = new CreateAppointmentCommand
        {
            PatientId = userId,
            DoctorId = request.DoctorId,
            AppointmentDateTime = request.AppointmentDateTime,
            ReasonForVisit = request.ReasonForVisit
        };

        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AppointmentDto>> GetById(Guid id)
    {
        var query = new GetAppointmentByIdQuery { AppointmentId = id };
        var result = await _mediator.Send(query);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet("patient/list")]
    public async Task<ActionResult<List<AppointmentDto>>> GetPatientAppointments([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "");
        var query = new GetPatientAppointmentsQuery
        {
            PatientId = userId,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("doctor/list")]
    public async Task<ActionResult<List<AppointmentDto>>> GetDoctorAppointments([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "");
        var query = new GetDoctorAppointmentsQuery
        {
            DoctorId = userId,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<AppointmentDto>> UpdateStatus(Guid id, [FromBody] UpdateAppointmentStatusRequest request)
    {
        if (!Enum.TryParse<AppointmentStatus>(request.Status, out var status))
            return BadRequest("Invalid appointment status");

        var command = new UpdateAppointmentStatusCommand
        {
            AppointmentId = id,
            Status = status
        };

        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> CancelAppointment(Guid id)
    {
        var command = new CancelAppointmentCommand { AppointmentId = id };
        var result = await _mediator.Send(command);

        if (!result)
            return NotFound();

        return NoContent();
    }
}

