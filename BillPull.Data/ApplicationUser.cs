using Microsoft.AspNetCore.Identity;

namespace BillPull.Data
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string FirstName { get; set; } = default!;

        public string LastName { get; set; } = default!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string FullName
        {
            get
            {
                return $"{FirstName} {LastName}";
            }
        }
    }
}