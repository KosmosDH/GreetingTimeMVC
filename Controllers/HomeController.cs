using GreetingTimeMVC.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace GreetingTimeMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IGreetingsMessage _greetingMessage;

        public HomeController(IGreetingsMessage greetingsMessage)
        {
            _greetingMessage = greetingsMessage;
        }

        public IActionResult Index()
        {
            return Content("Hello world!", "text/plain", Encoding.UTF8);
        }

        [HttpGet]
        public IActionResult Welcome()
        {
            string message = _greetingMessage.GetWelcomeMessage();
            return Content(message, "text/plain", Encoding.UTF8 );
        }

        public IActionResult Time()
        {
            return Content(DateTime.Now.ToString(), "text/plain", Encoding.UTF8);
        }

    }
}
