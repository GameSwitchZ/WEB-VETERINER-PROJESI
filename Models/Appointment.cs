

using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikTakip.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        [StringLength(500)]
        public string? Reason { get; set; }

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

        public int PetId { get; set; }

        public Pet Pet { get; set; } = null!;

        public int VeterinarianId { get; set; }

        public Veterinarian Veterinarian { get; set; } = null!;

        public int ClinicServiceId { get; set; }

        public ClinicService ClinicService { get; set; } = null!;

        public int ClinicId { get; set; }

        public Clinic Clinic { get; set; } = null!;

        public ICollection<VetNote> VetNotes { get; set; } = new List<VetNote>();
    }
}
