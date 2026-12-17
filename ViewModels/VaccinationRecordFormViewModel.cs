
using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikTakip.ViewModels

{
    public class VaccinationRecordFormViewModel
    {
        public int Id { get; set; }

        [Required]
        public int PetId { get; set; }

        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Aşı Adı")]
        public string VaccineName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Aşı tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Uygulama Tarihi")]
        public DateTime AdministeredAt { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Sonraki Aşı Tarihi")]
        public DateTime? NextDueAt { get; set; }

        [StringLength(500)]
        [Display(Name = "Notlar")]
        public string? Notes { get; set; }
    }
}

