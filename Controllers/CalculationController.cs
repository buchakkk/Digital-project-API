using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using DigitalProjectAPI.Services;

namespace DigitalProjectAPI.Controllers
{
    [ApiController]
    [Route("api/calculation")]
    public class CalculationController : ControllerBase
    {
        private readonly CalculationService _calculationService;
        private readonly ExcelService _excelService;
        private readonly IWebHostEnvironment _environment;

        private const string ExcelContentType =
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        public CalculationController(
            CalculationService calculationService,
            ExcelService excelService,
            IWebHostEnvironment environment)
        {
            _calculationService = calculationService;
            _excelService = excelService;
            _environment = environment;
        }


        // GET: скачивание шаблона Excel 

        /// <summary>
        /// Получение Excel-шаблона для расчёта стоимости проекта.
        /// </summary>
        /// <remarks>
        /// Формирует Excel-файл с листами для заполнения информации
        /// о специалистах, дополнительных расходах и параметрах проекта.
        /// </remarks>
        /// <returns>Excel-файл input-template.xlsx.</returns>
        /// <response code="200">Шаблон успешно сформирован.</response>
        [HttpGet]
        [ProducesResponseType(typeof(FileResult), 200)]
        [Produces(ExcelContentType)]
        public IActionResult Get()
        {
            byte[] template = _excelService.CreateTemplate();

            return File(
                template,
                ExcelContentType,
                "input-template.xlsx");
        }

        // POST: загрузка Excel и выполнение расчёта
        /// <summary>
        /// Расчёт стоимости и рентабельности digital-проекта.
        /// </summary>
        /// <remarks>
        /// Принимает заполненный Excel-файл и рассчитывает:
        /// - стоимость работы специалистов;
        /// - дополнительные расходы;
        /// - себестоимость проекта;
        /// - итоговую стоимость проекта;
        /// - прибыль;
        /// - рентабельность;
        /// - суммарные трудозатраты.
        /// </remarks>
        /// <param name="file">Заполненный Excel-файл формата XLSX.</param>
        /// <returns>Excel-файл с результатами расчёта.</returns>
        /// <response code="200">Расчёт успешно выполнен.</response>
        /// /// <response code="400">
        /// Входные данные содержат некорректные значения.
        /// </response>
        [HttpPost]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(FileResult), 200, ExcelContentType)]
        [ProducesResponseType(typeof(Dictionary<string, string>),
    400, "application/json")]
        public async Task<IActionResult> Post(IFormFile file)
        {
            // Получение загруженного файла
            using var stream = file.OpenReadStream();

            // Чтение исходных данных
            DigitalProjectAPI.Models.CalculationRequest request;

            try
            {
                request = _excelService.ReadExcel(stream);
            }
            catch (InvalidDataException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (InvalidCastException)
            {
                return BadRequest(new
                {
                    message = "Ошибка формата данных Excel. " +
                              "Проверьте числовые значения в таблице."
                });
            }

            // Выполнение финансового расчёта
            var result =
                await _calculationService.CalculateAsync(request);

            // Формирование итогового Excel
            byte[] resultFile =
                _excelService.WriteExcel(result);

            // Создание папки Output
            string outputDirectory = Path.Combine(
                _environment.ContentRootPath,
                "Output");

            Directory.CreateDirectory(outputDirectory);

            // Сохранение результата
            string outputPath = Path.Combine(
                outputDirectory,
                "result.xlsx");

            await System.IO.File.WriteAllBytesAsync(
                outputPath,
                resultFile);

            // Возвращение файла пользователю
            return File(
                resultFile,
                ExcelContentType,
                "result.xlsx");
        }
    }
}