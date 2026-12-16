

using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikTakip.ViewModels
{
    public class ClinicFormViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Klinik adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Klinik Adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adres zorunludur.")]
        [StringLength(250)]
        [Display(Name = "Adres")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        [Display(Name = "Telefon")]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        [Display(Name = "E-posta")]
        public string? Email { get; set; }

        [StringLength(200)]
        [Display(Name = "Çalışma Saatleri")]
        public string? OpeningHours { get; set; }
    }
}
