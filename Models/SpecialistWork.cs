namespace DigitalProjectAPI.Models
{
    public class SpecialistWork
    {
        public string Role { get; set; } = "";

        public decimal Hours { get; set; }

        public decimal HourlyRate { get; set; }

        public decimal Cost => Hours * HourlyRate;
    }
}