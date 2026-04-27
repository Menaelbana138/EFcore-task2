using EFcore_task2.Data;
using EFcore_task2.Models;
using Microsoft.EntityFrameworkCore;

var options = new DbContextOptionsBuilder<EventHubDbContext>()
    .UseSqlite("Data Source=eventhub.db")
    .Options;

using var context = new EventHubDbContext(options);

await context.Database.EnsureDeletedAsync();
await context.Database.EnsureCreatedAsync();

var org = new Organizer
{
    Name = "Laila",
    CompanyName = "Laila Events",
    IsVerified = true,
    Profile = new OrganizerProfile
    {
        Biography = "Tech event organizer",
        WebsiteUrl = "https://example.com/organizer",
        LogoFileName = "logo.png"
    }
};

var mainEvent = new Event
{
    Title = "TechConf 2026",
    Description = "Annual conference with breakout sessions",
    StartDate = new DateTime(2026, 5, 1, 9, 0, 0, DateTimeKind.Utc),
    EndDate = new DateTime(2026, 5, 3, 18, 0, 0, DateTimeKind.Utc),
    MaxAttendees = 500,
    Organizer = org
};

var session = new Event
{
    Title = "Workshop: EF Core",
    Description = "Model configuration deep-dive",
    StartDate = new DateTime(2026, 5, 2, 10, 0, 0, DateTimeKind.Utc),
    EndDate = new DateTime(2026, 5, 2, 12, 0, 0, DateTimeKind.Utc),
    MaxAttendees = 40,
    Organizer = org
};

org.Events.Add(mainEvent);
mainEvent.Sessions.Add(session);

context.Organizers.Add(org);

var attendee = new Attendee
{
    FullName = "Ahmad Mohammad",
    Email = "ahmed@example.com",
    Street = "10 Tahrir St",
    City = "Cairo",
    Country = "Egypt",
    PostalCode = "11511"
};

context.Attendees.Add(attendee);
await context.SaveChangesAsync();

context.EventRegistrations.Add(new EventRegistration
{
    Event = mainEvent,
    Attendee = attendee,
    NoteToOrganizer = "Please keep a seat in the front row.",
    RegisteredAtUtc = DateTime.UtcNow
});

await context.SaveChangesAsync();

if (attendee.Badge is null)
{
    attendee.Badge = new Badge
    {
        Number = 1001,
        IssuedOnUtc = DateTime.UtcNow,
        Tier = context.EventRegistrations.Count(r => r.AttendeeId == attendee.Id) >= 2
            ? BadgeTier.VIP
            : BadgeTier.Standard
    };
}

await context.SaveChangesAsync();

var reloaded = await context.Events
    .AsNoTracking()
    .Select(e => new
    {
        e.Title,
        Created = EF.Property<DateTime>(e, "CreatedOnUtc"),
        Modified = EF.Property<DateTime?>(e, "ModifiedOnUtc")
    })
    .FirstAsync();

Console.WriteLine("EventHub — database created: eventhub.db");
Console.WriteLine($"Event: {reloaded.Title}");
Console.WriteLine($"Internal audit (shadow): CreatedOnUtc = {reloaded.Created:O}, ModifiedOnUtc = {reloaded.Modified:O}");
Console.WriteLine("Done.");
