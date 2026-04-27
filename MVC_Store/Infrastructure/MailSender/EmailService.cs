using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace MVC_Store.Infrastructure.MailSender
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendPasswordResetEmailAsync(string toEmail, string resetLink)
        {
            var settings = _config.GetSection("EmailSettings");
            var smtpHost = settings["SmtpHost"] ?? throw new Exception("SmtpHost eksik");
            var smtpPort = int.Parse(settings["SmtpPort"] ?? "587");
            var senderEmail = settings["SenderEmail"] ?? throw new Exception("SenderEmail eksik");
            var senderName = settings["SenderName"] ?? "E-Ticaret";
            var password = settings["Password"] ?? throw new Exception("Password eksik");
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(
                settings["SenderName"],
                settings["SenderEmail"]
            ));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = "Şifre Sıfırlama";

            message.Body = new TextPart("html")
            {
                Text = $@"
                <h2>Şifre Sıfırlama</h2>
                <p>Aşağıdaki linke tıklayarak şifrenizi sıfırlayabilirsiniz:</p>
                <a href='{resetLink}'>Şifremi Sıfırla</a>
                <p>Link 1 saat geçerlidir.</p>
            "
            };

            using var client = new SmtpClient();
            await client.ConnectAsync(settings["SmtpHost"],
                int.Parse(settings["SmtpPort"]!),
                SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(settings["SmtpUserName"], settings["Password"]);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}
