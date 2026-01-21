using BarcodeGenerator.Models;
using BarcodeGenerator.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace BarcodeGenerator.Controllers
{
    public class HomeController : Controller
    {
        private readonly BarcodeService _barcodeService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(BarcodeService barcodeService, ILogger<HomeController> logger)
        {
            _barcodeService = barcodeService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.Barcode = null;
            return View(model: string.Empty);
        }

        [HttpPost]
        public IActionResult Index(string data)
        {
            if (string.IsNullOrEmpty(data))
            {
                return Index();
            }
            return View(model: data);
        }

        [HttpGet]
        public IActionResult DisplayBarcode(string data, string description = "")
        {
            if (string.IsNullOrEmpty(data))
            {
                return BadRequest("Data is required");
            }
            var barcode = _barcodeService.GenerateBarcode(data,description);
            return File(barcode, "image/png");
        }

        [HttpGet("api/barcode/generate")]
        public IActionResult GenerateBarcode(string data,string description = "")
        {
            if(string.IsNullOrEmpty(data))
            {
                return BadRequest("Data is required");
            }

            var barcode = _barcodeService.GenerateBarcode(data,description);
            return File(barcode, "image/png");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
