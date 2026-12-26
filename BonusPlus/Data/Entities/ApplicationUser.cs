using BonusPlus.Common.Enums;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace BonusPlus.Data.Entities
{
    // Имейлът, паролата (като хеш) и телефонът идват от IdentityUser.
    public class ApplicationUser : IdentityUser
    {
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        public Department Department { get; set; }

        public bool IsActive { get; set; }

        // Няма set, затова EF Core не създава колона за него.
        public string FullName => $"{FirstName} {LastName}";
    }
}
