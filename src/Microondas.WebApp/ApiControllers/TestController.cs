using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Microondas.WebApp.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult CheckConnection()
        {
            return Ok();
        }
    }
}
