
using SendMailAPI.Models.DTOs;

namespace SendMailAPI.Services.Interfaces
{
    public interface ISaveMail
    {
        void Save(SendMailDto sendMailDto);
    }
}
