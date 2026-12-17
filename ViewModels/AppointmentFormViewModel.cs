

using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikTakip.ViewModels
{
    public class AppointmentFormViewModel
    {
        [Required(ErrorMessage = "Evcil hayvan seçiniz.")]
        [Range(1, int.MaxValue)]
        [Display(Name = "Evcil Hayvan")]
        public int PetId { get; set; }

        [Required(ErrorMessage = "Veteriner seçiniz.")]
        [Range(1, int.MaxValue)]
        [Display(Name = "Veteriner")]
        public int VeterinarianId { get; set; }

        [Required(ErrorMessage = "Hizmet seçiniz.")]
        [Range(1, int.MaxValue)]
        [Display(Name = "Hizmet")]
        public int ClinicServiceId { get; set; }

        [Required(ErrorMessage = "Randevu tarihi seçiniz.")]
        [Display(Name = "Randevu Tarihi ve Saati")]
        public DateTime AppointmentDate { get; set; }

        [StringLength(500)]
        [Display(Name = "Randevu Nedeni")]
        public string? Reason { get; set; }
    }
}
