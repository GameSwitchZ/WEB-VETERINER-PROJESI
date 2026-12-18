

using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikTakip.Models
{
    public class Pet
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(40)]
        public string Species { get; set; } = string.Empty;

        [StringLength(60)]
        public string? Breed { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [StringLength(20)]
        public string? Gender { get; set; }

        [Range(typeof(decimal), "0.01", "300",
        ParseLimitsInInvariantCulture = true)]
        public decimal? WeightKg { get; set; }

        public int OwnerId { get; set; }

        public Owner Owner { get; set; } = null!;

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

        public ICollection<VaccinationRecord> VaccinationRecords { get; set; } = new List<VaccinationRecord>();

        public ICollection<VetNote> VetNotes { get; set; } = new List<VetNote>();
    }
}
