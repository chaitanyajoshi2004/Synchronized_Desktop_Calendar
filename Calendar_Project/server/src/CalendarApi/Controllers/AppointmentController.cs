// Controllers/AppointmentsController.cs
using CalendarApi.Models;
using CalendarApi.Data;
using Microsoft.AspNetCore.Mvc;

namespace CalendarApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly AppDbContext _db;
    public AppointmentsController(AppDbContext db) => _db = db;

    [HttpGet]
    public IActionResult GetAppointments()
    {
        var appointments = _db.Appointments.ToList();
        return Ok(appointments);
    }
}
