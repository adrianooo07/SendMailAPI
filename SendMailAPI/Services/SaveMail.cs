using SendMailAPI.Models;
using SendMailAPI.Models.DTOs;
using SendMailAPI.Services.Interfaces;

namespace SendMailAPI.Services
{
    public class SaveMail : ISaveMail
    {
        private readonly SendmailContext _context;

        public SaveMail(SendmailContext context)
        {
            _context = context;
        }

        public void Save(SendMailDto sendMailDto)
        {
            Email email = new Email
            {
                Id = Guid.NewGuid(),
                To = sendMailDto.To,
                Subject = sendMailDto.Subject,
                Body = sendMailDto.Body
            };

            _context.Emails.Add(email);
            _context.SaveChanges();
        }
    }
}
