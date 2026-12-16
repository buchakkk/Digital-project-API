namespace DigitalProjectAPI.Models
{
    public class CalculationRequest
    {
        // Список специалистов
        public List<SpecialistWork> Specialists { get; set; }
            = new List<SpecialistWork>();

        // Список дополнительных расходов
        public List<AdditionalExpense> Expenses { get; set; }
            = new List<AdditionalExpense>();

        // Желаемая прибыль
        public decimal DesiredProfit { get; set; }

        // Минимальная рентабельность
        public decimal MinimumProfitability { get; set; }
    }
}