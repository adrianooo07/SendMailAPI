
using Microsoft.AspNetCore.Mvc;
using SendMailAPI.Models.DTOs;
using SendMailAPI.Services.Interfaces;

namespace SendMailAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SendMailController : ControllerBase
    {
        private readonly ISend _send;

        public SendMailController(ISend send)
        {
            _send = send;
        }

        [HttpPost]
        public IActionResult SendMail(SendMailDto sendMailDto)
        {
            try
            {
                _send.SendMail(sendMailDto);

                return StatusCode(201, new
                {
                    message = "Sikeres email kuldes es adatbazisba mentes."
                });
            }
            catch (Exception e)
            {
                return StatusCode(500, new
                {
                    message = e.Message
                });
            }
        }
    }
}
