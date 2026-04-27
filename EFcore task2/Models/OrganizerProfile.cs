using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFcore_task2.Models;

[Table("OrganizerProfiles")]
public class OrganizerProfile
{
    [Key]
    [ForeignKey(nameof(Organizer))]
    public int OrganizerId { get; set; }

    [Required]
    public Organizer Organizer { get; set; } = null!;

    [MaxLength(2000)]
    public string? Biography { get; set; }

    [MaxLength(500)]
    public string? WebsiteUrl { get; set; }

    [MaxLength(500)]
    public string? LogoFileName { get; set; }
}
