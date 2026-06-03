using System;
using System.Collections.Generic;
using System.Text;
using Template.Domain.Entity.Base;

namespace Template.Domain.Entity.Users.DatabaseObject
{
    public class RefreshToken : EntityBase
    {
        public string Token { get; set; } = null!;
        public DateTime ExpiresAt { get; set; }
        public bool IsRevoked { get; set; }
        public string UserId { get; set; } = default!;
        public ApplicationUser User { get; set; } = default!;
    }
}
