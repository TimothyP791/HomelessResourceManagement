using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using HomelessResourceManagement.Models;
using Microsoft.Identity.Client;

namespace HomelessResourceManagement.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        // Establish DbSet properties for each model class to create corresponding tables in the database
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<CaseNote> CaseNotes { get; set; }
        public DbSet<CaseRecord> CaseRecords { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<ResourceReferral> ResourceReferrals { get; set; }

            protected override void OnModelCreating(ModelBuilder builder)
            {
                base.OnModelCreating(builder);

                // Configure the relationships between the models
                // Client -> CaseRecord
                builder.Entity<CaseRecord>()
                    .HasOne(c => c.Client)
                    .WithMany(c => c.CaseRecords)
                    .HasForeignKey(c => c.ClientId)
                    .OnDelete(DeleteBehavior.Restrict);

                // CaseRecord -> CaseNote
                builder.Entity<CaseNote>()
                    .HasOne(n => n.CaseRecord)
                    .WithMany(n => n.CaseNotes)
                    .HasForeignKey(n => n.CaseRecordId)
                    .OnDelete(DeleteBehavior.Restrict);

                // CaseRecord -> Appointment
                builder.Entity<Appointment>()
                    .HasOne(a => a.CaseRecord)
                    .WithMany(c => c.Appointments)
                    .HasForeignKey(a => a.CaseRecordId)
                    .OnDelete(DeleteBehavior.Restrict);

                // CaseRecord -> ResourceReferral
                builder.Entity<ResourceReferral>()
                    .HasOne(r => r.CaseRecord)
                    .WithMany(c => c.ResourceReferals)
                    .HasForeignKey(r => r.CaseRecordId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Resource -> ResourceReferral
                builder.Entity<ResourceReferral>()
                    .HasOne(r => r.Resource)
                    .WithMany(r => r.ResourceReferrals)
                    .HasForeignKey(r => r.ResourceId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Caseworker assignment
                builder.Entity<CaseRecord>()
                    .HasOne(c => c.AssignedCaseworker)
                    .WithMany()
                    .HasForeignKey(c => c.AssignedCaseWorkerId)
                    .OnDelete(DeleteBehavior.SetNull);

                // CaseNote Author
                builder.Entity<CaseNote>()
                    .HasOne(n => n.CreatedByUser)
                    .WithMany()
                    .HasForeignKey(n => n.CreatedByUserId)
                    .OnDelete(DeleteBehavior.SetNull);
            }
    }
}

    