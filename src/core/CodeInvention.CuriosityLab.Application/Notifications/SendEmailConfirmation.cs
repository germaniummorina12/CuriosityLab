using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using CodeInvention.CuriosityLab.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Web;

namespace CodeInvention.CuriosityLab.Application.Notifications
{
    public class SendEmailConfirmation
    {
        public record Notification(string email, string token) : INotification;
        public class NotificationHandler : INotificationHandler<Notification>
        {
            private readonly IEmailService _emailService;
            private readonly IConfiguration _configuration;
            private readonly IApplicationDbContext _context;
            private readonly IHttpContextAccessor _contextAccessor;
            private readonly ILogger<NotificationHandler> _logger;

            public NotificationHandler(IEmailService emailService, IConfiguration configuration, IApplicationDbContext context, IHttpContextAccessor contextAccessor, ILogger<NotificationHandler> logger)
            {
                _emailService = emailService;
                _configuration = configuration;
                _context = context;
                _contextAccessor = contextAccessor;
                _logger = logger;
            }

            public async Task Handle(Notification notification, CancellationToken cancellationToken)
            {
                var template = await _context.Templates.FirstOrDefaultAsync(t => t.Name == TemplatesEnum.ConfirmEmail.ToString());
                if (template == null)
                {
                    _logger.LogWarning("ConfirmEmail template not found; skipping confirmation email for {Email}", notification.email);
                    return;
                }

                var user = await _context.Users.FirstOrDefaultAsync(t => t.Email.ToLower() == notification.email.ToLower());

                var requestUrl = _contextAccessor.HttpContext.Request.Headers["Origin"].ToString();
                var confirmationLink = GenerateConfirmationLink(requestUrl, notification.email, notification.token);

                var message = template.Body
                    .Replace("[FIRST_NAME]", user?.Name ?? "")
                    .Replace("[LINK]", confirmationLink)
                    .Replace("{{color}}", template.Color ?? "#000000");

                var result = await _emailService.Send(new List<string> { notification.email }, template.Subject, message, cancellationToken);
                if (!result.Success)
                {
                    _logger.LogWarning("Confirmation email failed for {Email}: {Message}", notification.email, result.Message);
                }
            }
            private string GenerateConfirmationLink(string requestUrl, string email, string token)
            {
                var confirmationLink = requestUrl + string.Format(_configuration["ApplicationEndPoints:Confirmation"], HttpUtility.UrlEncode(email), HttpUtility.UrlEncode(token));
                return confirmationLink;
            }
        }

    }
}
