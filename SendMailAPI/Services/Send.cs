using SendMailAPI.Services.Interfaces;
using SendMailAPI.Models.DTOs;
using System.Xml.Schema;
using MimeKit;
using Microsoft.AspNetCore.Identity;
using MailKit.Net.Smtp;
using MailKit.Security;
using MailKit;

namespace SendMailAPI.Services
{
    public class Send : ISend
    {
        private readonly IConfiguration _configuration;

        public Send(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void SendMail(SendMailDto sendMailDto)
        {
            var email = new MimeMessage();

            email.From.Add(MailboxAddress.Parse(_configuration.GetSection("EmailSettings:EmailUsername").Value!));
            email.To.Add(MailboxAddress.Parse(sendMailDto.To));
            email.Subject = sendMailDto.Subject;
            email.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = sendMailDto.Body };

            using var smtp = new SmtpClient();

            smtp.Connect(_configuration.GetSection("EmailSettings:EmailHost").Value!,587,SecureSocketOptions.StartTls);

            smtp.Authenticate(_configuration.GetSection("EmailSettings:EmailUsername").Value!, _configuration.GetSection("EmailSettings:EmailPassword").Value!);

            smtp.Send(email);
            smtp.Disconnect(true);
        }
    }
}
