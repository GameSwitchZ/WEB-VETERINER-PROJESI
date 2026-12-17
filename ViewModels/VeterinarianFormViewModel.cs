

using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikTakip.ViewModels
{
    public class VeterinarianFormViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Ad zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Ad")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Soyad")]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [Display(Name = "Telefon")]
        public string? PhoneNumber { get; set; }

        [StringLength(100)]
        [Display(Name = "Uzmanlık Alanı")]
        public string? Specialization { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Çalışma Günleri")]
        public string WorkingDays { get; set; } = "1,2,3,4,5";

        [Required]
        [Display(Name = "Başlangıç Saati")]
        public string StartTime { get; set; } = "09:00";

        [Required]
        [Display(Name = "Bitiş Saati")]
        public string EndTime { get; set; } = "17:00";

        [Range(1, int.MaxValue,
            ErrorMessage = "Bir klinik seçiniz.")]
        [Display(Name = "Klinik")]
        public int ClinicId { get; set; }
    }
}
