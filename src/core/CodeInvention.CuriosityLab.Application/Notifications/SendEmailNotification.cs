using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using CodeInvention.CuriosityLab.Domain.Entities;
using CodeInvention.CuriosityLab.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CodeInvention.CuriosityLab.Application.Notifications
{
    public class SendEmailNotification
    {
        public record Notification(int userId, string email, string password, string firstName) : INotification;

        public class NotificationHandler : INotificationHandler<Notification>
        {
            private readonly IEmailService _emailService;
            private readonly IHttpContextAccessor _contextAccessor;
            private readonly IApplicationDbContext _context;
            private readonly ILogger<NotificationHandler> _logger;

            public NotificationHandler(
               IEmailService emailService, IHttpContextAccessor contextAccessor, IApplicationDbContext context, ILogger<NotificationHandler> logger)
            {
                _emailService = emailService;
                _contextAccessor = contextAccessor;
                _context = context;
                _logger = logger;
            }
            public async Task Handle(Notification notification, CancellationToken cancellationToken)
            {
                var template = await _context.Templates.FirstOrDefaultAsync(t => t.Name == TemplatesEnum.SecondWelcomeEmail.ToString());
                if (template == null)
                {
                    _logger.LogWarning("WelcomeEmail template not found; skipping welcome email for user {UserId}", notification.userId);
                    return;
                }

                if (template != null)
                {
                    var user = _context.Users.FirstOrDefault(u => u.Id == notification.userId);
                    var address = await _context.Addresses.FirstOrDefaultAsync(a => a.UserId == notification.userId, cancellationToken);

                    var message = template.Body;
                    var encodedEmail = Uri.EscapeDataString(notification.email);
                    var link = _contextAccessor.HttpContext.Request.Headers["Origin"].ToString() + "?login_hint=" + encodedEmail;

                    message = message.Replace("{{user}}", user?.Name ?? "");
                    message = message.Replace("{{addressStreet}}", address?.Street ?? "");
                    message = message.Replace("{{location}}", $"{address?.PostalCode} {address?.City}".Trim());
                    message = message.Replace("[FIRST_NAME]", notification.firstName);
                    message = message.Replace("[EMAIL]", notification.email);
                    message = message.Replace("[PASSWORD]", notification.password);
                    message = message.Replace("[LINK]", link);
                    message = message.Replace("{{color}}", template.Color ?? "#000000");

                    var result = await _emailService.Send(new List<string> { notification.email }, template.Subject, message, cancellationToken);
                    if (!result.Success)
                    {
                        _logger.LogWarning("Welcome email failed for user {UserId}: {Message}", notification.userId, result.Message);
                    }
                }
            }
        }
    }
}
