using EventHub.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHub.Data
{
    public class EventHubContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=.;Database=EventHubDB;User Id=sa;Password=aboaboud3200;TrustServerCertificate=True;");
            }
        }

        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<EventRegistration> EventRegistrations { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Badge - Attendee
            modelBuilder.Entity<Badge>(builder =>
            {
                builder.HasKey(b => b.Id);

                builder.Property(b => b.Id)
                       .ValueGeneratedNever();

                builder.Property(b => b.BadgeNumber)
                       .IsRequired();

                builder.HasIndex(b => b.BadgeNumber)
                       .IsUnique();

                builder.Property(b => b.Tier)
                       .IsRequired();

                builder.HasOne(b => b.Attendee)
                       .WithOne(a => a.Badge)
                       .HasForeignKey<Badge>(b => b.Id);
            });


            // EventRegistration
            modelBuilder.Entity<EventRegistration>(builder =>
            {
                builder.HasKey(er => new { er.AttendeeId, er.EventId });

                builder.HasOne(er => er.Attendee)
                       .WithMany(a => a.EventRegistrations)
                       .HasForeignKey(er => er.AttendeeId);

                builder.HasOne(er => er.Event)
                       .WithMany(e => e.EventRegistrations)
                       .HasForeignKey(er => er.EventId);


                builder.Property(er => er.RegistrationDate)
                   .HasDefaultValueSql("GETDATE()");
            });



            //Shadow Properties for Event
            modelBuilder.Entity<Event>(builder =>
            {
                builder.HasOne(e => e.Organizer)
                       .WithMany(o => o.Events)
                       .HasForeignKey(e => e.OrganizerId);

                builder.HasOne(e => e.ParentEvent)
                       .WithMany(e => e.Sessions)
                       .HasForeignKey(e => e.ParentEventId)
                       .OnDelete(DeleteBehavior.Restrict);

                builder.Property<DateTime>("CreatedAt")
                       .HasDefaultValueSql("GETDATE()");

                builder.Property<DateTime>("LastModified")
                       .HasDefaultValueSql("GETDATE()");
            });
        }
    }
}
