using Microsoft.AspNetCore.Identity;
using System.Text.Json.Serialization;

namespace CodeInvention.CuriosityLab.Domain.Entities
{
    public class UserRole : IdentityUserRole<int>
    {
        public virtual User User { get; set; }

        public virtual Role Role { get; set; }
    }
}
