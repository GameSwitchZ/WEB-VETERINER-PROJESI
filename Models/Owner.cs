
using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikTakip.Models
{
    public class Owner
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Address { get; set; }

        public ICollection<Pet> Pets { get; set; } = new List<Pet>();
    }
}
