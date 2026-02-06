using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Interfaces;

namespace MyApp.Api.Controllers
{

    [ApiController]
    [Route("api/mobile")]
    public class MobileController : ControllerBase
    {
        private readonly IMobileMessageService _service;

        public MobileController(IMobileMessageService service)
        {
            _service = service;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] string message)
        {
            await _service.SaveMessage(message);
            return Ok("Message received from mobile");
        }
    }

}
