using CalendarApi.Models;

namespace CalendarApi.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        // Seed users first
        if (!db.Users.Any())
        {
            db.Users.AddRange(
                new User { Id = Guid.NewGuid(), Name = "Chaitanya" },
                new User { Id = Guid.NewGuid(), Name = "Alice" }
            );
            db.SaveChanges();
        }

        // Seed appointments
        if (!db.Appointments.Any())
        {
            var firstUser = db.Users.FirstOrDefault();
            if (firstUser != null)
            {
                db.Appointments.Add(
                    new Appointment
                    {
                        Id = 1,
                        Title = "Demo Meeting",
                        Description = "This is a seeded appointment",
                        StartUtc = DateTime.UtcNow.AddHours(1),
                        EndUtc = DateTime.UtcNow.AddHours(2),
                        UserId = firstUser.Id.ToString(), // <-- Assign UserId
                        CreatedBy = firstUser.Name,
                        LastModifiedUtc = DateTime.UtcNow,
                        Version = 1
                    }
                );
                db.SaveChanges();
            }
        }
    }
}
