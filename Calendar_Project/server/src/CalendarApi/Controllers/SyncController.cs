using CalendarApi.DTOs;
using CalendarApi.Models;
using CalendarApi.Data;
using Microsoft.AspNetCore.Mvc;

namespace CalendarApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // <-- this makes the route /api/sync
    public class SyncController : ControllerBase
    {
        private readonly AppDbContext _db;

        public SyncController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public IActionResult PostAppointment([FromBody] AppointmentDto dto)
        {
            if (dto == null) return BadRequest();

            var appointment = new Appointment
            {
                Title = dto.Title,
                Description = dto.Description,
                StartUtc = dto.StartUtc,
                EndUtc = dto.EndUtc,
                UserId = dto.UserId
            };

            _db.Appointments.Add(appointment);
            _db.SaveChanges();

            return Ok(appointment);
        }
    }
}
