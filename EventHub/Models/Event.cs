using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHub.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MaxAttendees { get; set; }

        //Organizer Relation
        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; } = null!;



        //Self Reference Relation
        public int? ParentEventId { get; set; }
        public Event? ParentEvent { get; set; }

        public ICollection<Event> Sessions { get; set; } = [];

        // Attendee Relation
        public ICollection<EventRegistration> EventRegistrations { get; set; } = [];

    }
}
