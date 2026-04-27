using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFcore_task2.Models;

[Table("Organizers")]
public class Organizer
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = null!;

    [MaxLength(300)]
    public string? CompanyName { get; set; }

    public bool IsVerified { get; set; }

    public OrganizerProfile? Profile { get; set; }

    [InverseProperty(nameof(Event.Organizer))]
    public ICollection<Event> Events { get; set; } = new List<Event>();
}
