

using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikTakip.Models
{
    public class VetNote
    {
        public int Id { get; set; }

        [Required]
        [StringLength(2000)]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int PetId { get; set; }

        public Pet Pet { get; set; } = null!;

        public int VeterinarianId { get; set; }

        public Veterinarian Veterinarian { get; set; } = null!;

        public int? AppointmentId { get; set; }

        public Appointment? Appointment { get; set; }
    }
}
