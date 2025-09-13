using CalendarApi.Data;
using CalendarApi.Hubs;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("CalendarDb"));
builder.Services.AddSignalR();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Seed database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbSeeder.Seed(db);
}

// Enable Swagger
app.UseSwagger();
app.UseSwaggerUI();

// Serve static files (UI)
app.UseDefaultFiles(); // Serves index.html by default
app.UseStaticFiles();

// Routing & authorization
app.UseRouting();
app.UseAuthorization();

app.MapControllers();
app.MapHub<CalendarHub>("/calendarHub");

app.Run();
