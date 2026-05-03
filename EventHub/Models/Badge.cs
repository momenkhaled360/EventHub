using EventHub.Models.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHub.Models
{
    public class Badge
    {
        public int Id { get; set; }  
        public string BadgeNumber { get; set; } = default!;
        public DateTime IssuedDate { get; set; }
        public BadgeTier Tier { get; set; }
        public Attendee Attendee { get; set; } = null!;
    }
}
