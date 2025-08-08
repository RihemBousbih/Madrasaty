using Microsoft.AspNetCore.Mvc;

namespace MadrasatyBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Index()
        {
            return Ok(new { Title = "Home Page", Message = "MadrasatyBackend API is running" });
        }
    }
}