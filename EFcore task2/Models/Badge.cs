using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EFcore_task2.Models;

[Table("Badges")]
[Index(nameof(Number), IsUnique = true)]
[Index(nameof(AttendeeId), IsUnique = true)]
public class Badge
{
    [Key]
    public int Id { get; set; }

    [Required]
    [ForeignKey(nameof(Attendee))]
    public int AttendeeId { get; set; }

    [Required]
    public Attendee Attendee { get; set; } = null!;

    [Required]
    [Range(1, int.MaxValue)]
    public int Number { get; set; }

    [Required]
    public DateTime IssuedOnUtc { get; set; }

    [Required]
    public BadgeTier Tier { get; set; } = BadgeTier.Standard;
}
