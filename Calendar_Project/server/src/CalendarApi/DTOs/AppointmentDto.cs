namespace CalendarApi.DTOs;

public class AppointmentDto
{
    public required string Title { get; set; }
    public required string Description { get; set; }
    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    public required string UserId { get; set; }
}
