using DigitalProjectAPI.Models;

namespace DigitalProjectAPI.Services
{
    public class CalculationService
    {
        private readonly HttpClient _httpClient;

        public CalculationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public decimal CalculateLaborCost(
            CalculationRequest request)
        {
            return request.Specialists.Sum(s => s.Cost);
        }

        public async Task<decimal> CalculateAdditionalCostsAsync(
            CalculationRequest request)
        {
            decimal total = 0;

            foreach (var expense in request.Expenses)
            {
                total += await expense.GetAmountInRublesAsync(
                    _httpClient);
            }

            return total;
        }

        public decimal CalculateTotalCost(
            decimal laborCost,
            decimal additionalCosts)
        {
            return laborCost + additionalCosts;
        }

        public decimal CalculatePrice(
            decimal totalCost,
            decimal desiredProfit)
        {
            return totalCost + desiredProfit;
        }

        public decimal CalculateProfit(
            decimal price,
            decimal totalCost)
        {
            return price - totalCost;
        }

        public decimal CalculateProfitability(
            decimal profit,
            decimal totalCost)
        {
            return totalCost == 0
                ? 0
                : profit / totalCost * 100;
        }

        public async Task<CalculationResult> CalculateAsync(
            CalculationRequest request)
        {
            decimal laborCost =
                CalculateLaborCost(request);

            decimal additionalCosts =
                await CalculateAdditionalCostsAsync(request);

            decimal totalCost =
                CalculateTotalCost(laborCost, additionalCosts);

            decimal price =
                CalculatePrice(totalCost, request.DesiredProfit);

            decimal profit =
                CalculateProfit(price, totalCost);

            decimal profitability =
                CalculateProfitability(profit, totalCost);

            decimal totalHours =
                request.Specialists.Sum(s => s.Hours);

            string warning =
                profitability < request.MinimumProfitability
                ? "Низкая рентабельность. Рекомендуется повысить цену."
                : "Рентабельность соответствует норме";

            return new CalculationResult
            {
                LaborCost = laborCost,
                AdditionalCosts = additionalCosts,
                TotalCost = totalCost,
                Price = price,
                Profit = profit,
                Profitability = Math.Round(profitability, 2),
                TotalHours = totalHours,
                Warning = warning
            };
        }
    }
}