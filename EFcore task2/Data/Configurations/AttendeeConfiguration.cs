using EFcore_task2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFcore_task2.Data.Configurations;

public class AttendeeConfiguration : IEntityTypeConfiguration<Attendee>
{
    public void Configure(EntityTypeBuilder<Attendee> builder)
    {
        builder.ToTable("Attendees");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.FullName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(e => e.Street).IsRequired().HasMaxLength(500);
        builder.Property(e => e.City).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Country).IsRequired().HasMaxLength(200);
        builder.Property(e => e.PostalCode).IsRequired().HasMaxLength(20);

        builder.HasIndex(e => e.Email)
            .IsUnique();

        builder.HasOne(a => a.Badge)
            .WithOne(b => b.Attendee)
            .HasForeignKey<Badge>(b => b.AttendeeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(a => a.Registrations)
            .WithOne(r => r.Attendee)
            .HasForeignKey(r => r.AttendeeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
