
using System.ComponentModel.DataAnnotations;

namespace HermesExpress.Models
{
    public class Address
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Street { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string House { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Apartment { get; set; }

        [StringLength(300)]
        public string? Comment { get; set; }

        public bool IsDefault { get; set; }

        public User User { get; set; } = null!;
    }
}
