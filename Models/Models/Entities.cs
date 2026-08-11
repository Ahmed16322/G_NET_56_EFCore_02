using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace G_NET_56_EFCore_02
{
    [Table("Organizers")]
    public class Organizer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(150)]
        public string CompanyName { get; set; }

        public bool IsVerified { get; set; }

        // Navigation Properties
        public OrganizerProfile Profile { get; set; }
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }

    [Table("OrganizerProfiles")]
    public class OrganizerProfile
    {
        [Key, ForeignKey("Organizer")]
        public int OrganizerId { get; set; }

        [MaxLength(500)]
        public string Bio { get; set; }

        [MaxLength(200)]
        public string Website { get; set; }

        [MaxLength(250)]
        public string LogoUrl { get; set; }

        // Navigation Property
        public Organizer Organizer { get; set; }
    }

    // Entity configured via Separate Configuration Class
    public class Attendee
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public Address Address { get; set; } // Complex / Owned Type

        public Badge Badge { get; set; }
        public ICollection<EventAttendee> EventAttendees { get; set; } = new List<EventAttendee>();
    }

    // Entity configured via Separate Configuration Class
    public class Badge
    {
        public int Id { get; set; }
        public string BadgeNumber { get; set; }
        public DateTime IssuedDate { get; set; }
        public BadgeTier Tier { get; set; }

        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; }
    }

    // Entity configured via Fluent API in OnModelCreating
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MaxAttendees { get; set; }

        // Organizer FK
        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; }

        // Self-referencing (Parent Event / Sessions)
        public int? ParentEventId { get; set; }
        public Event ParentEvent { get; set; }
        public ICollection<Event> Sessions { get; set; } = new List<Event>();

        // Many-to-Many Join Entity
        public ICollection<EventAttendee> EventAttendees { get; set; } = new List<EventAttendee>();
    }

    // Entity configured via Fluent API in OnModelCreating
    public class EventAttendee
    {
        public int EventId { get; set; }
        public Event Event { get; set; }

        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; }

        public string Note { get; set; }
        public DateTime RegistrationDate { get; set; }
    }
}