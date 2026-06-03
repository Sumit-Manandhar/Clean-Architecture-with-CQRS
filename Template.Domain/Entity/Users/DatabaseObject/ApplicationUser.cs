using Microsoft.AspNetCore.Identity;
using Template.Shared.Enumerations;

namespace Template.Domain.Entity.Users.DatabaseObject
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = null!;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = null!;
        public DateTime? LastLoginDate { get; set; }
        public DateTime? LastPasswordResetDate { get; set; }
        public int InvalidAttempts { get; set; }
        public bool IsLocked { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
        public UserStatus Status { get; set; }
        public string? ReferralCode { get; set; }
    }
}
