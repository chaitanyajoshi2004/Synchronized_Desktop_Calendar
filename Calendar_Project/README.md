# Synchronized Desktop Calendar (Starter)

This repository contains a minimal, **runnable skeleton** for a Synchronized Desktop Calendar:
- `server/` - ASP.NET Core Web API + SignalR hub (minimal implementation).
- `client/` - WPF (.NET) desktop client (simplified UI) that connects to the server via SignalR.

**What you need to run**
- .NET SDK 7.0 or 8.0 (https://dotnet.microsoft.com/)
- (Windows) Visual Studio 2022/2023 with .NET Desktop Development workload to run the WPF app, or use `dotnet` CLI for build.
- Optional: SQL Server or change connection string to use SQLite (the server currently uses an in-memory DB for simplicity).

**Quickstart**
1. Extract the zip.
2. Start the server:
   - Open `server/SynchronizedCalendar.Server.sln` in Visual Studio or:
     ```
     cd server/src/CalendarApi
     dotnet run
     ```
   - The server listens on `http://localhost:5000` by default.
3. Start the client:
   - Open `client/SynchronizedCalendar.Client.sln` in Visual Studio and run the WPF project `CalendarClient.WPF`.
   - Or run via CLI:
     ```
     cd client/src/CalendarClient.WPF
     dotnet run
     ```
4. The client connects to the server SignalR hub and shows simple appointment list and buttons to create demo appointment.

**Notes**
- This is a starter template: business logic, persistence with a production-grade DB, authentication, offline mode, and full conflict resolution are left as exercises.
- Use EF Core and proper DB setup for production. See `/docs` in earlier design notes (not included here).

