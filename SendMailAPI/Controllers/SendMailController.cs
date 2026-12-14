
using Microsoft.AspNetCore.Mvc;
using SendMailAPI.Models.DTOs;
using SendMailAPI.Services.Interfaces;

namespace SendMailAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SendMailController : ControllerBase
    {
        private readonly ISend send;

        public SendMailController(ISend send)
        {
            this.send = send;
        }

        [HttpPost]
        public IActionResult SendMail(SendMailDto sendMailDto)
        {
            send.SendMail(sendMailDto);

            return StatusCode(201, new { message = "sikeres kuldes" });
        }
    }
}
