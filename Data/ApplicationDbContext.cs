using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WMVCS_ST10484249.Models;

namespace WMVCS_ST10484249.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets for all entities
        public DbSet<Volunteer> Volunteers { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Sample> Samples { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<SystemSetting> SystemSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure ApplicationUser
            builder.Entity<ApplicationUser>(entity =>
            {
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Phone).HasMaxLength(20);
                entity.Property(e => e.EmergencyContact).HasMaxLength(500);
                entity.Property(e => e.Notes).HasMaxLength(1000);
                entity.Property(e => e.Role).HasConversion<int>();
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Configure Volunteer
            builder.Entity<Volunteer>(entity =>
            {
                entity.HasKey(e => e.VolunteerId);
                entity.Property(e => e.Skills).HasMaxLength(1000);
                entity.Property(e => e.Availability).HasMaxLength(1000);
                entity.Property(e => e.EmergencyContact).HasMaxLength(500);
                entity.Property(e => e.Notes).HasMaxLength(2000);
                entity.HasOne(e => e.User)
                    .WithMany(e => e.Volunteers)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Project
            builder.Entity<Project>(entity =>
            {
                entity.HasKey(e => e.ProjectId);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(2000);
                entity.Property(e => e.Objectives).HasMaxLength(2000);
                entity.Property(e => e.Location).HasMaxLength(500);
                entity.Property(e => e.Status).HasConversion<int>();
                entity.HasOne(e => e.CreatedByUser)
                    .WithMany(e => e.CreatedProjects)
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure Event
            builder.Entity<Event>(entity =>
            {
                entity.HasKey(e => e.EventId);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(2000);
                entity.Property(e => e.MeetPoint).HasMaxLength(500);
                entity.Property(e => e.RequiredEquipment).HasMaxLength(1000);
                entity.Property(e => e.Instructions).HasMaxLength(2000);
                entity.Property(e => e.Status).HasConversion<int>();
                entity.HasOne(e => e.Project)
                    .WithMany(e => e.Events)
                    .HasForeignKey(e => e.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.CreatedByUser)
                    .WithMany(e => e.CreatedEvents)
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure Attendance
            builder.Entity<Attendance>(entity =>
            {
                entity.HasKey(e => e.AttendanceId);
                entity.Property(e => e.Notes).HasMaxLength(1000);
                entity.Property(e => e.Status).HasConversion<int>();
                entity.HasOne(e => e.Event)
                    .WithMany(e => e.Attendances)
                    .HasForeignKey(e => e.EventId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Volunteer)
                    .WithMany(e => e.Attendances)
                    .HasForeignKey(e => e.VolunteerId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Sample
            builder.Entity<Sample>(entity =>
            {
                entity.HasKey(e => e.SampleId);
                entity.Property(e => e.Notes).HasMaxLength(2000);
                entity.Property(e => e.MediaLocation).HasMaxLength(1000);
                entity.Property(e => e.ClientGeneratedId).HasMaxLength(100);
                entity.Property(e => e.LastSyncError).HasMaxLength(1000);
                entity.Property(e => e.SyncStatus).HasConversion<int>();
                entity.HasOne(e => e.Project)
                    .WithMany(e => e.Samples)
                    .HasForeignKey(e => e.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Volunteer)
                    .WithMany(e => e.Samples)
                    .HasForeignKey(e => e.VolunteerId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Notification
            builder.Entity<Notification>(entity =>
            {
                entity.HasKey(e => e.NotificationId);
                entity.Property(e => e.Message).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Details).HasMaxLength(1000);
                entity.Property(e => e.RelatedEntityType).HasMaxLength(100);
                entity.Property(e => e.ActionUrl).HasMaxLength(500);
                entity.Property(e => e.Type).HasConversion<int>();
                entity.Property(e => e.Priority).HasConversion<int>();
                entity.HasOne(e => e.User)
                    .WithMany(e => e.Notifications)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure AuditLog
            builder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(e => e.AuditId);
                entity.Property(e => e.ActionType).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ResourceType).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Details).HasMaxLength(2000);
                entity.Property(e => e.IpAddress).HasMaxLength(45);
                entity.Property(e => e.UserAgent).HasMaxLength(500);
                entity.Property(e => e.SessionId).HasMaxLength(100);
                entity.Property(e => e.OldValues).HasMaxLength(1000);
                entity.Property(e => e.NewValues).HasMaxLength(1000);
                entity.Property(e => e.Severity).HasConversion<int>();
                entity.HasOne(e => e.User)
                    .WithMany(e => e.AuditLogs)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Configure SystemSetting
            builder.Entity<SystemSetting>(entity =>
            {
                entity.HasKey(e => e.Key);
                entity.Property(e => e.Key).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Value).IsRequired();
                entity.Property(e => e.Category).HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.PreviousValue).HasMaxLength(1000);
                entity.HasOne(e => e.UpdatedByUser)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedBy)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Add indexes for performance
            builder.Entity<Sample>()
                .HasIndex(e => new { e.ProjectId, e.Timestamp });
            
            builder.Entity<Sample>()
                .HasIndex(e => e.SyncStatus);
            
            builder.Entity<Sample>()
                .HasIndex(e => e.ClientGeneratedId);
            
            builder.Entity<Attendance>()
                .HasIndex(e => new { e.EventId, e.VolunteerId });
            
            builder.Entity<Notification>()
                .HasIndex(e => new { e.UserId, e.IsRead });
            
            builder.Entity<AuditLog>()
                .HasIndex(e => new { e.UserId, e.Timestamp });
            
            builder.Entity<AuditLog>()
                .HasIndex(e => new { e.ResourceType, e.ResourceId });
        }
    }
}
