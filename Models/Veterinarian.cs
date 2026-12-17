
using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikTakip.Models
{
    public class Veterinarian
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

        [Phone]
        public string? PhoneNumber { get; set; }

        [StringLength(100)]
        public string? Specialization { get; set; }
        [StringLength(30)]
        public string WorkingDays { get; set; } = "1,2,3,4,5";

        // 0=Pazar, 1=Pazartesi, ... 6=Cumartesi

        [Required]
        public string StartTime { get; set; } = "09:00";

        [Required]
        public string EndTime { get; set; } = "17:00";
        public int ClinicId { get; set; }

        public Clinic Clinic { get; set; } = null!;

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

        public ICollection<VetNote> VetNotes { get; set; } = new List<VetNote>();
    }
}
