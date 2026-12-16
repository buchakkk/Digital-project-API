using System.Globalization;
using System.Xml.Linq;

namespace DigitalProjectAPI.Models
{
    public class AdditionalExpense
    {
        public string Name { get; set; } = "";

        public decimal Amount { get; set; }

        public string Currency { get; set; } = "RUB";

        // Проверка валюты расхода
        public bool IsForeignCurrency()
        {
            return Currency != "RUB";
        }

        // Получение курса валюты
        public async Task<decimal> GetCurrencyRateAsync(
            HttpClient httpClient)
        {
            string url =
                "https://www.cbr.ru/scripts/XML_daily.asp";

            using var stream =
                await httpClient.GetStreamAsync(url);

            var document = XDocument.Load(stream);

            var currency = document
                .Descendants("Valute")
                .First(x =>
                    x.Element("CharCode")!.Value == Currency);

            var culture = CultureInfo.GetCultureInfo("ru-RU");

            decimal value = decimal.Parse(
                currency.Element("Value")!.Value, culture);

            decimal nominal = decimal.Parse(
                currency.Element("Nominal")!.Value, culture);

            return value / nominal;
        }

        // Пересчёт суммы в рубли
        public decimal ConvertToBaseCurrency(decimal rate)
        {
            return Amount * rate;
        }

        // Получение суммы в базовой валюте
        public async Task<decimal> GetAmountInRublesAsync(
            HttpClient httpClient)
        {
            if (!IsForeignCurrency())
            {
                return Amount;
            }

            decimal rate =
                await GetCurrencyRateAsync(httpClient);

            return ConvertToBaseCurrency(rate);
        }
    }
}