using Microsoft.AspNetCore.Mvc;
using Services.Upload;

namespace TestTask2.Controllers
{
    public class UploadController : Controller
    {
        private readonly IExcelProcessingService _excelProcessingService;

        public UploadController(IExcelProcessingService excelProcessingService)
        {
            _excelProcessingService = excelProcessingService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Message"] = "Ошибка: Файл не выбран.";
                return RedirectToAction("Index");
            }

            try
            {
                await _excelProcessingService.ProcessExcelFileAsync(file.OpenReadStream());
                TempData["Message"] = "Файл успешно обработан и данные загружены в БД.";
            }
            catch (Exception ex)
            {
                var errorMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += " | Inner Exception: " + ex.InnerException.Message;
                }

                TempData["Message"] = $"Произошла ошибка при обработке файла: {errorMessage}";
            }

            return RedirectToAction("Index");
        }
    }
}