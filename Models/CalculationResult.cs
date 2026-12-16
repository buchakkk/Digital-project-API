namespace DigitalProjectAPI.Models
{
    public class CalculationResult
    {
        // Стоимость труда специалистов
        public decimal LaborCost { get; set; }

        // Сумма дополнительных расходов
        public decimal AdditionalCosts { get; set; }

        // Общая себестоимость
        public decimal TotalCost { get; set; }

        // Рекомендуемая цена
        public decimal Price { get; set; }

        // Ожидаемая прибыль
        public decimal Profit { get; set; }

        // Рентабельность
        public decimal Profitability { get; set; }

        // Общая трудоёмкость
        public decimal TotalHours { get; set; }

        // Предупреждение
        public string Warning { get; set; } = "";
    }
}