using EFcore_task2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFcore_task2.Data.Configurations;

public class EventRegistrationConfiguration : IEntityTypeConfiguration<EventRegistration>
{
    public void Configure(EntityTypeBuilder<EventRegistration> builder)
    {
        builder.ToTable("EventRegistrations");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.NoteToOrganizer)
            .HasMaxLength(2000);

        builder.Property(e => e.RegisteredAtUtc)
            .IsRequired();

        builder.HasIndex(e => new { e.EventId, e.AttendeeId })
            .IsUnique();

        builder.HasOne(r => r.Event)
            .WithMany(e => e.Registrations)
            .HasForeignKey(r => r.EventId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
