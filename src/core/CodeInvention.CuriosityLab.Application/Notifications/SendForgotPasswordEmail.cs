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
    public class SendForgotPasswordEmail
    {
        public record Notification(string email, string resetPasswordToken) : INotification;
        public class NotificationHandler : INotificationHandler<Notification>
        {
            private readonly IConfiguration _configuration;
            private readonly IEmailService _emailService;
            private readonly IApplicationDbContext _context;
            private readonly IHttpContextAccessor _contextAccessor;
            private readonly ILogger<NotificationHandler> _logger;

            public NotificationHandler(IConfiguration configuration, IEmailService emailService, IApplicationDbContext context, IHttpContextAccessor contextAccessor, ILogger<NotificationHandler> logger)
            {
                _configuration = configuration;
                _emailService = emailService;
                _context = context;
                _contextAccessor = contextAccessor;
                _logger = logger;
            }

            public async Task Handle(Notification notification, CancellationToken cancellationToken)
            {
                var template = await _context.Templates.FirstOrDefaultAsync(t => t.Name == TemplatesEnum.ForgotPasswordEmail.ToString());
                if (template == null)
                {
                    _logger.LogWarning("ForgotPasswordEmail template not found; skipping reset email for {Email}", notification.email);
                    return;
                }

                var user = await _context.Users.FirstOrDefaultAsync(t => t.Email.ToLower() == notification.email.ToLower());

                var requestUrl = _contextAccessor.HttpContext.Request.Headers["Origin"].ToString();
                var resetPasswordLink = GenerateResetPasswordLink(requestUrl, notification.email, notification.resetPasswordToken);

                var message = template.Body
                    .Replace("[FIRST_NAME]", user?.Name ?? "")
                    .Replace("[LINK]", resetPasswordLink)
                    .Replace("{{color}}", template.Color ?? "#000000");

                var result = await _emailService.Send(new List<string> { notification.email }, template.Subject, message, cancellationToken);
                if (!result.Success)
                {
                    _logger.LogWarning("Reset password email failed for {Email}: {Message}", notification.email, result.Message);
                }
            }

            private string GenerateResetPasswordLink(string requestUrl, string email, string resetToken)
            {
                string resetLink = requestUrl + string.Format(_configuration["ApplicationEndPoints:ResetPassword"], HttpUtility.UrlEncode(email), HttpUtility.UrlEncode(resetToken));
                return resetLink;
            }
        }
    }
}
