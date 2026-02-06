using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Interfaces;

namespace MyApp.Api.Controllers
{

    [ApiController]
    [Route("api/mobile")]
    public class MobileController : ControllerBase
    {
        private readonly IMobileMessageService _service;


        // hello
        public MobileController(IMobileMessageService service)
        {
            _service = service;
        }
        /// <summary>
        /// Enter your message here and it will be saved to the database. This endpoint is designed for mobile applications to send messages to the server. The message will be processed and stored for later retrieval or analysis.
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] string message)
        {
            await _service.SaveMessage(message);
            return Ok("Message received from mobile");
        }
    }

}
