using EventHub.Models.enums;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHub.Models
{
    public class Organizer
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? CompanyName { get; set; }

        public VerificationStatus VerifiedStatus { get; set; }

        //Profile
        public OrganizerProfile Profile { get; set; } = null!;

        //Event
        public ICollection<Event> Events { get; set; } = [];



    }
}
