using Microsoft.AspNetCore.Mvc;
using assignment4.Services;

namespace assignment4.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IAppGreetingService _greetingService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            IConfiguration configuration,
            IAppGreetingService greetingService,
            ILogger<HomeController> logger)
        {
            _configuration = configuration;
            _greetingService = greetingService;
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewBag.AppName = _configuration["AppSettings:AppName"];
            ViewBag.Message = _greetingService.GetGreeting();

            _logger.LogInformation("Index page accessed");

            return View();
        }
    }
}

