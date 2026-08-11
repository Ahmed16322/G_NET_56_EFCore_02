using G_NET_56_EFCore_02.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Reflection.Emit;

namespace G_NET_56_EFCore_02
{
    public class AppDbContext : DbContext
    {
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<EventAttendee> EventAttendees { get; set; }

             protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=EventHubDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Apply Separate Configuration Classes (Attendee & Badge)
            modelBuilder.ApplyConfiguration(new AttendeeConfiguration());
            modelBuilder.ApplyConfiguration(new BadgeConfiguration());

            // 2. Direct Fluent API for Event
            modelBuilder.Entity<Event>(entity =>
            {
                entity.ToTable("Events");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Title)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(e => e.Description)
                      .HasMaxLength(1000);

                // Shadow Properties for tracking internal timestamps
                entity.Property<DateTime>("CreatedAt")
                      .HasDefaultValueSql("GETUTCDATE()");

                entity.Property<DateTime>("LastModified")
                      .HasDefaultValueSql("GETUTCDATE()");

                // Relationship: Organizer -> Events (One-to-Many)
                entity.HasOne(e => e.Organizer)
                      .WithMany(o => o.Events)
                      .HasForeignKey(e => e.OrganizerId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Self-Referencing Relationship: Parent Event -> Sessions
                entity.HasOne(e => e.ParentEvent)
                      .WithMany(e => e.Sessions)
                      .HasForeignKey(e => e.ParentEventId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // 3. Direct Fluent API for EventAttendee (Many-to-Many Join Entity)
            modelBuilder.Entity<EventAttendee>(entity =>
            {
                entity.ToTable("EventAttendees");

                // Composite Primary Key
                entity.HasKey(ea => new { ea.EventId, ea.AttendeeId });

                entity.Property(ea => ea.Note)
                      .HasMaxLength(500);

                entity.Property(ea => ea.RegistrationDate)
                      .HasDefaultValueSql("GETUTCDATE()");

                entity.HasOne(ea => ea.Event)
                      .WithMany(e => e.EventAttendees)
                      .HasForeignKey(ea => ea.EventId);

                entity.HasOne(ea => ea.Attendee)
                      .WithMany(a => a.EventAttendees)
                      .HasForeignKey(ea => ea.AttendeeId);
            });
        }

        // Automatically update "LastModified" shadow property on SaveChanges
        public override int SaveChanges()
        {
            var entries = ChangeTracker.Entries<Event>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Property("CreatedAt").CurrentValue = DateTime.UtcNow;
                    entry.Property("LastModified").CurrentValue = DateTime.UtcNow;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Property("LastModified").CurrentValue = DateTime.UtcNow;
                }
            }

            return base.SaveChanges();
        }
    }
}