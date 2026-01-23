using System;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetGreetings()
        {
            string responseMessage = "Hello World from Controller!";
            return Ok(responseMessage);
        }
    }
}
