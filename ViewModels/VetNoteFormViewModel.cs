using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikTakip.ViewModels
{
    public class VetNoteFormViewModel
    {
        [Required]
        public int AppointmentId { get; set; }

        [Required(ErrorMessage = "Muayene notu zorunludur.")]
        [StringLength(2000,
            ErrorMessage = "Not en fazla 2000 karakter olabilir.")]
        [Display(Name = "Muayene Notu")]
        public string Content { get; set; } = string.Empty;
    }
}
