namespace VeterinerKlinikTakip.Dtos

{
    public class AvailableSlotDto
    {
        public int VeterinarianId { get; set; }

        public string VeterinarianName { get; set; } = string.Empty;

        public DateTime AppointmentDate { get; set; }

        public int DurationMinutes { get; set; }

        public decimal Price { get; set; }

        public string ClinicName { get; set; } = string.Empty;
    }
}
