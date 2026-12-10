

using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikTakip.Models
{
    public class Clinic
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        [StringLength(200)]
        public string? OpeningHours { get; set; }

        public ICollection<Veterinarian> Veterinarians { get; set; } = new List<Veterinarian>();

        public ICollection<ClinicService> Services { get; set; } = new List<ClinicService>();

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
