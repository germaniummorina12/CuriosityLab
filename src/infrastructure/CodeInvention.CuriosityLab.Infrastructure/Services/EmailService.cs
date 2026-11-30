using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using CodeInvention.CuriosityLab.Application.Common.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace CodeInvention.CuriosityLab.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;
        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }
        public async Task<EmailSendResultModel> Send(IEnumerable<string> recipients, string subject, string body, CancellationToken cancellationToken = default)
        {
            if (!recipients.Any())
                return new EmailSendResultModel { Success = false, Message = "No recipients provided" };

            try
            {
                var name = _configuration["Smtp:FromName"];
                var emailAddress = _configuration["Smtp:FromAddress"];
                var host = _configuration["Smtp:Host"];
                var port = int.Parse(_configuration["Smtp:Port"]!);
                var username = _configuration["Smtp:Username"];
                var password = _configuration["Smtp:Password"];
                var useSsl = bool.Parse(_configuration["Smtp:UseSsl"]!);

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(name, emailAddress));
                foreach (var recipient in recipients)
                    message.To.Add(MailboxAddress.Parse(recipient));
                message.Subject = subject;
                message.Body = new TextPart("html") { Text = body };

                using var client = new SmtpClient();
                await client.ConnectAsync(host, port, useSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls, cancellationToken);
                await client.AuthenticateAsync(username, password, cancellationToken);
                await client.SendAsync(message, cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);

                return new EmailSendResultModel { Success = true, Message = "Email sent" };
            } 
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Recipients}", string.Join(", ", recipients));
                return new EmailSendResultModel { Success = false, Message = "Failed to send email", Error = ex.Message };
            }
        }
        public async Task<EmailSendResultModel> SendWithAttachments(IEnumerable<string> recipients, string subject, string body, IEnumerable<FileResponseModel> attachments, CancellationToken cancellationToken = default)
        {
            if (!recipients.Any())
                return new EmailSendResultModel { Success = false, Message = "No recipients provided" };

            try
            {
                var name = _configuration["Smtp:FromName"];
                var emailAddress = _configuration["Smtp:FromAddress"];
                var host = _configuration["Smtp:Host"];
                var port = int.Parse(_configuration["Smtp:Port"]!);
                var username = _configuration["Smtp:Username"];
                var password = _configuration["Smtp:Password"];
                var useSsl = bool.Parse(_configuration["Smtp:UseSsl"]!);

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(name, emailAddress));
                foreach (var recipient in recipients)
                    message.To.Add(MailboxAddress.Parse(recipient));
                message.Subject = subject;
                var builder = new BodyBuilder
                {
                    HtmlBody = body
                };
                if (attachments != null && attachments.Any())
                {
                    foreach (var attachment in attachments)
                    {
                        if (attachment != null)
                        {
                            builder.Attachments.Add(attachment.FileName, attachment.File, ContentType.Parse(attachment.ContentType));
                        }
                    }
                }

                message.Body = builder.ToMessageBody();

                using var client = new SmtpClient();
                await client.ConnectAsync(host, port, useSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls, cancellationToken);
                await client.AuthenticateAsync(username, password, cancellationToken);
                await client.SendAsync(message, cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);

                return new EmailSendResultModel { Success = true, Message = "Email sent" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Recipients}", string.Join(", ", recipients));
                return new EmailSendResultModel { Success = false, Message = "Failed to send email", Error = ex.Message };
            }
        }
    }
}
