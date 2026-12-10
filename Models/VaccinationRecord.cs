
using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikTakip.Models
{
    public class VaccinationRecord
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string VaccineName { get; set; } = string.Empty;

        [Required]
        public DateTime AdministeredAt { get; set; }

        public DateTime? NextDueAt { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        public int PetId { get; set; }

        public Pet Pet { get; set; } = null!;
    }
}
