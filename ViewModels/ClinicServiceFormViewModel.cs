

using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikTakip.ViewModels
{
    public class ClinicServiceFormViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Hizmet adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Hizmet Adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Range(typeof(decimal), "0", "10000000",
            ErrorMessage = "Geçerli bir ücret giriniz.")]
        [Display(Name = "Ücret (TL)")]
        public decimal Price { get; set; }

        [Range(1, 480,
            ErrorMessage = "Hizmet süresi 1-480 dakika arasında olmalıdır.")]
        [Display(Name = "Süre (Dakika)")]
        public int DurationMinutes { get; set; } = 30;

        [Range(1, int.MaxValue,
            ErrorMessage = "Bir klinik seçiniz.")]
        [Display(Name = "Klinik")]
        public int ClinicId { get; set; }
    }
}
