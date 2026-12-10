
using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikTakip.Models
{
    public class ClinicService
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(typeof(decimal), "0", "10000000")]
        public decimal Price { get; set; }

        [Range(1, 480)]
        public int DurationMinutes { get; set; }

        public int ClinicId { get; set; }

        public Clinic Clinic { get; set; } = null!;

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
