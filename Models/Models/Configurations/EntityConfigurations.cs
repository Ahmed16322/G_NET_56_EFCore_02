using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_NET_56_EFCore_02.Configurations
{
    public class AttendeeConfiguration : IEntityTypeConfiguration<Attendee>
    {
        public void Configure(EntityTypeBuilder<Attendee> builder)
        {
            builder.ToTable("Attendees");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.FullName)
                   .IsRequired()
                   .HasMaxLength(120);

            builder.Property(a => a.Email)
                   .IsRequired()
                   .HasMaxLength(150);

            // Configuring Address as Owned Entity Type
            builder.OwnsOne(a => a.Address, addressBuilder =>
            {
                addressBuilder.Property(ad => ad.Street).HasMaxLength(200);
                addressBuilder.Property(ad => ad.City).HasMaxLength(100);
                addressBuilder.Property(ad => ad.Country).HasMaxLength(100);
                addressBuilder.Property(ad => ad.PostalCode).HasMaxLength(20);
            });
        }
    }

    public class BadgeConfiguration : IEntityTypeConfiguration<Badge>
    {
        public void Configure(EntityTypeBuilder<Badge> builder)
        {
            builder.ToTable("Badges");

            builder.HasKey(b => b.Id);

            builder.Property(b => b.BadgeNumber)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(b => b.Tier)
                   .HasConversion<string>(); // Stores Enum as String in DB

            // One-to-One with Attendee
            builder.HasOne(b => b.Attendee)
                   .WithOne(a => a.Badge)
                   .HasForeignKey<Badge>(b => b.AttendeeId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}