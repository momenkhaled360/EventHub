using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace EventHub.Models
{
    public class Attendee
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;

        public Address HomeAddress { get; set; } = default!;

        public Badge? Badge { get; set; }

        // Event Relation
        public ICollection<EventRegistration> EventRegistrations { get; set; } = [];

    }
}
