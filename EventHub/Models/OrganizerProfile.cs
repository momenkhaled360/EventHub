using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHub.Models
{
    public class OrganizerProfile
    {
        public int Id { get; set; }   // PK + FK

        public string? Bio { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? LogoUrl { get; set; }

        [ForeignKey(nameof(Id))]
        public Organizer Organizer { get; set; } = null!;

    }
}
