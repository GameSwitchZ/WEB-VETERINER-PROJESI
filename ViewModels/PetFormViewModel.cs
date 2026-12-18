
using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikTakip.ViewModels
{
    public class PetFormViewModel
    {
        [Required(ErrorMessage = "Hayvan adı zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Hayvan Adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hayvan türü zorunludur.")]
        [StringLength(40)]
        [Display(Name = "Tür")]
        public string Species { get; set; } = string.Empty;

        [StringLength(60)]
        [Display(Name = "Irk")]
        public string? Breed { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Doğum Tarihi")]
        public DateTime? DateOfBirth { get; set; }

        [StringLength(20)]
        [Display(Name = "Cinsiyet")]
        public string? Gender { get; set; }

        [Range(typeof(decimal), "0.01", "300",
        ParseLimitsInInvariantCulture = true,
        ErrorMessage = "Kilo 0.01 ile 300 kg arasında olmalıdır.")]
        [Display(Name = "Kilo (kg)")]
        public decimal? WeightKg { get; set; }
    }
}
