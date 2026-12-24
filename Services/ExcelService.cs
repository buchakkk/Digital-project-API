using ClosedXML.Excel;
using DigitalProjectAPI.Models;

namespace DigitalProjectAPI.Services
{
    public class ExcelService
    {
        // Создание шаблона Excel
        public byte[] CreateTemplate()
        {
            using var workbook = new XLWorkbook();

            // Лист специалистов
            var specialists =
                workbook.Worksheets.Add("Специалисты");

            specialists.Cell("A1").Value = "Роль";
            specialists.Cell("B1").Value = "Часы";
            specialists.Cell("C1").Value = "Стоимость часа";

            specialists.Cell("A2").Value = "Дизайнер";
            specialists.Cell("B2").Value = 20;
            specialists.Cell("C2").Value = 1000;

            specialists.Cell("A3").Value = "Разработчик";
            specialists.Cell("B3").Value = 30;
            specialists.Cell("C3").Value = 1500;

            // Лист расходов
            var expenses =
                workbook.Worksheets.Add("Расходы");

            expenses.Cell("A1").Value = "Название";
            expenses.Cell("B1").Value = "Сумма";
            expenses.Cell("C1").Value = "Валюта";

            expenses.Cell("A2").Value = "Плагины";
            expenses.Cell("B2").Value = 3000;
            expenses.Cell("C2").Value = "RUB";

            // Лист параметров
            var parameters =
                workbook.Worksheets.Add("Параметры");

            parameters.Cell("A1").Value = "Желаемая прибыль";
            parameters.Cell("B1").Value = "Минимальная рентабельность";

            parameters.Cell("A2").Value = 15000;
            parameters.Cell("B2").Value = 25;

            // Оформление
            foreach (var sheet in workbook.Worksheets)
            {
                sheet.Row(1).Style.Font.Bold = true;
                sheet.Columns().AdjustToContents();
            }

            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            return stream.ToArray();
        }

        private void CheckNumber(IXLCell cell)
        {
            string address =
                $"Лист «{cell.Worksheet.Name}», ячейка {cell.Address}";

            if (cell.DataType != XLDataType.Number ||
                !cell.TryGetValue<decimal>(out var value))
            {
                throw new InvalidDataException(
                    $"{address}: необходимо ввести число.");
            }

            if (value < 0)
            {
                throw new InvalidDataException(
                    $"{address}: отрицательные значения запрещены.");
            }
        }

        // Чтение исходных данных
        public CalculationRequest ReadExcel(Stream stream)
        {
            using var workbook = new XLWorkbook(stream);

            var request = new CalculationRequest();

            // Специалисты
            var specialistsSheet =
                workbook.Worksheet("Специалисты");

            foreach (var row in specialistsSheet.RowsUsed().Skip(1))
            {
                CheckNumber(row.Cell(2));
                CheckNumber(row.Cell(3));

                request.Specialists.Add(new SpecialistWork
                {
                    Role = row.Cell(1).GetString(),
                    Hours = row.Cell(2).GetValue<decimal>(),
                    HourlyRate = row.Cell(3).GetValue<decimal>()
                });
            }

            // Дополнительные расходы
            var expensesSheet =
                workbook.Worksheet("Расходы");

            foreach (var row in expensesSheet.RowsUsed().Skip(1))
            {
                CheckNumber(row.Cell(2));

                request.Expenses.Add(new AdditionalExpense
                {
                    Name = row.Cell(1).GetString(),
                    Amount = row.Cell(2).GetValue<decimal>(),
                    Currency = row.Cell(3).GetString()
                });
            }

            // Параметры
            var parametersSheet =
                workbook.Worksheet("Параметры");

            CheckNumber(parametersSheet.Cell("A2"));
            CheckNumber(parametersSheet.Cell("B2"));

            request.DesiredProfit =
                parametersSheet.Cell("A2").GetValue<decimal>();

            request.MinimumProfitability =
                parametersSheet.Cell("B2").GetValue<decimal>();

            return request;
        }

        // Формирование итогового Excel-файла
        public byte[] WriteExcel(CalculationResult result)
        {
            using var workbook = new XLWorkbook();

            var sheet = workbook.Worksheets.Add("Результат");

            sheet.Cell("A1").Value = "Показатель";
            sheet.Cell("B1").Value = "Значение";

            sheet.Cell("A2").Value = "Стоимость труда, руб.";
            sheet.Cell("B2").Value = result.LaborCost;

            sheet.Cell("A3").Value = "Дополнительные расходы, руб.";
            sheet.Cell("B3").Value = result.AdditionalCosts;

            sheet.Cell("A4").Value = "Себестоимость, руб.";
            sheet.Cell("B4").Value = result.TotalCost;

            sheet.Cell("A5").Value = "Рекомендуемая цена, руб.";
            sheet.Cell("B5").Value = result.Price;

            sheet.Cell("A6").Value = "Ожидаемая прибыль, руб.";
            sheet.Cell("B6").Value = result.Profit;

            sheet.Cell("A7").Value = "Рентабельность, %";
            sheet.Cell("B7").Value = result.Profitability;

            sheet.Cell("A8").Value = "Трудоёмкость, ч";
            sheet.Cell("B8").Value = result.TotalHours;

            sheet.Cell("A9").Value = "Предупреждение";
            sheet.Cell("B9").Value = result.Warning;

            sheet.Range("A1:B1").Style.Font.Bold = true;

            sheet.Range("A1:B1").Style.Fill.BackgroundColor =
                XLColor.LightGray;

            sheet.Range("B2:B7").Style.NumberFormat.Format =
                "#,##0.00";

            sheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            return stream.ToArray();
        }
    }
}