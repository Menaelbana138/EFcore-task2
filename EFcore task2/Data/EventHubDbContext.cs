using EFcore_task2.Data.Configurations;
using EFcore_task2.Models;
using Microsoft.EntityFrameworkCore;

namespace EFcore_task2.Data;

public class EventHubDbContext : DbContext
{
    public EventHubDbContext(DbContextOptions<EventHubDbContext> options)
        : base(options)
    {
    }

    public DbSet<Organizer> Organizers => Set<Organizer>();
    public DbSet<OrganizerProfile> OrganizerProfiles => Set<OrganizerProfile>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Attendee> Attendees => Set<Attendee>();
    public DbSet<EventRegistration> EventRegistrations => Set<EventRegistration>();
    public DbSet<Badge> Badges => Set<Badge>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new AttendeeConfiguration());
        modelBuilder.ApplyConfiguration(new EventRegistrationConfiguration());

        modelBuilder.Entity<Event>(entity =>
        {
            entity.ToTable("Events");

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(300);

            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(8000);

            entity.Property(e => e.StartDate)
                .IsRequired();

            entity.Property(e => e.MaxAttendees)
                .IsRequired();

            const string createdName = "CreatedOnUtc";
            const string modifiedName = "ModifiedOnUtc";
            entity.Property<DateTime>(createdName);
            entity.Property<DateTime?>(modifiedName);

            entity.HasOne(e => e.Organizer)
                .WithMany(o => o.Events)
                .HasForeignKey(e => e.OrganizerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ParentEvent)
                .WithMany(p => p.Sessions)
                .HasForeignKey(e => e.ParentEventId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    public override int SaveChanges()
    {
        StampEventAuditFields();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        StampEventAuditFields();
        return base.SaveChangesAsync(cancellationToken);
    }

    private const string EventCreatedOnUtc = "CreatedOnUtc";
    private const string EventModifiedOnUtc = "ModifiedOnUtc";

    private void StampEventAuditFields()
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<Event>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Property(EventCreatedOnUtc).CurrentValue = now;
                entry.Property(EventModifiedOnUtc).CurrentValue = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(EventModifiedOnUtc).CurrentValue = now;
            }
        }
    }
}
