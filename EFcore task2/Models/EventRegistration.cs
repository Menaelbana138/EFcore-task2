namespace EFcore_task2.Models;

public class EventRegistration
{
    public int Id { get; set; }

    public int EventId { get; set; }
    public Event Event { get; set; } = null!;

    public int AttendeeId { get; set; }
    public Attendee Attendee { get; set; } = null!;

    public string? NoteToOrganizer { get; set; }

    public DateTime RegisteredAtUtc { get; set; }
}
