using SendMailAPI.Models.DTOs;

namespace SendMailAPI.Services.Interfaces
{
    public interface ISend
    {
        void SendMail(SendMailDto sendMailDto);
    }
}
