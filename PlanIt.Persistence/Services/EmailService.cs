using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

namespace PlanIt.Persistence.Services
{
    public class EmailService()
    {
        public static async Task SendEmailAsync(string to, string subject = "", string body = "", bool isBodyHTML = false)
        {
            MailMessage message = new MailMessage("zolfisahand1386@gmail.com", to);
            message.Subject = !string.IsNullOrEmpty(subject) ? subject : "No Subject";
            message.Body = !string.IsNullOrEmpty(body) ? body : "";
            message.IsBodyHtml = isBodyHTML;
            using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
            {
                smtp.Credentials = new NetworkCredential("zolfisahand1386@gmail.com", "jzepzktpmdgeejdf");
                smtp.EnableSsl = true;
                try
                {
                    await smtp.SendMailAsync(message);
                }
                catch (Exception ex)
                {
                    throw new Exception("Exception caught in SendEmail(): {0}", ex);
                }
            }
        }
    }
}
