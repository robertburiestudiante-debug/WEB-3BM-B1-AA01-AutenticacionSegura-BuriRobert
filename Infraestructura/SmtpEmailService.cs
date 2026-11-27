using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using TallerAutomotrizAuth.Negocio.Interfaces;

namespace TallerAutomotrizAuth.Infraestructura
{
    public class SmtpEmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public SmtpEmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task EnviarCorreoAsync(string destinatario, string asunto, string cuerpoHtml)
        {
            var host = _config["EmailSettings:Host"] ?? "smtp.gmail.com";
            var port = int.Parse(_config["EmailSettings:Port"] ?? "587");
            var senderName = _config["EmailSettings:SenderName"] ?? "Taller Automotriz";
            var senderEmail = _config["EmailSettings:SenderEmail"];
            var password = _config["EmailSettings:Password"];

            if (string.IsNullOrWhiteSpace(senderEmail) || string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException("Faltan las credenciales SMTP en User Secrets.");
            }

            var mensaje = new MimeMessage();
            mensaje.From.Add(new MailboxAddress(senderName, senderEmail));
            mensaje.To.Add(MailboxAddress.Parse(destinatario));
            mensaje.Subject = asunto;
            mensaje.Body = new TextPart("html") { Text = cuerpoHtml };

            using var cliente = new SmtpClient();
            await cliente.ConnectAsync(host, port, SecureSocketOptions.StartTls);
            await cliente.AuthenticateAsync(senderEmail, password);
            await cliente.SendAsync(mensaje);
            await cliente.DisconnectAsync(true);
        }
    }
}