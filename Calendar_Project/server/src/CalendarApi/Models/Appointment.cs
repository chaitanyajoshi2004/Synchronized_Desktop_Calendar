public class Appointment
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    public required string UserId { get; set; }

    // Additional properties used by DbSeeder
    public string? CreatedBy { get; set; }
    public DateTime? LastModifiedUtc { get; set; }
    public int Version { get; set; }
}