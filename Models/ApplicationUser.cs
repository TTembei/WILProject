using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace WMVCS_ST10484249.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Phone { get; set; }

        [Required]
        public UserRole Role { get; set; } = UserRole.Volunteer;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? LastLoginAt { get; set; }

        public new bool TwoFactorEnabled { get; set; } = false;

        [MaxLength(500)]
        public string? EmergencyContact { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        // Navigation properties
        public virtual ICollection<Volunteer> Volunteers { get; set; } = new List<Volunteer>();
        public virtual ICollection<Project> CreatedProjects { get; set; } = new List<Project>();
        public virtual ICollection<Event> CreatedEvents { get; set; } = new List<Event>();
        public virtual ICollection<Sample> Samples { get; set; } = new List<Sample>();
        public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    }

    public enum UserRole
    {
        Admin = 0,
        ProjectManager = 1,
        FieldOfficer = 2,
        Volunteer = 3,
        Viewer = 4
    }
}
