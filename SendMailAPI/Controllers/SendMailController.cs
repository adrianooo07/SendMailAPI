using Microsoft.AspNetCore.Http;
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
        public void SendMail(SendMailDto sendMailDto)
        {
            send.SendMail(SendMailDto);
            StatusCode(201, "");
        }
    }
}
