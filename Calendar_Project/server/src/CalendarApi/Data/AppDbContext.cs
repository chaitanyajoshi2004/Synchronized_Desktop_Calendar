using Microsoft.EntityFrameworkCore;
using CalendarApi.Models;

namespace CalendarApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<User> Users => Set<User>();  // Add this
}
