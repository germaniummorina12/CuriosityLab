using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using CodeInvention.CuriosityLab.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace CodeInvention.CuriosityLab.Application.Features.Auth
{
    public class Login
    {
        public record Command(string email, string password, string captchaToken) : IRequest<Response>;

        public class CommandHandler : IRequestHandler<Command, Response>
        {
            private readonly UserManager<User> _userManager;
            private readonly IMediator _mediator;

            public CommandHandler(UserManager<User> userManager, IMediator mediator)
            {
                _userManager = userManager;
                _mediator = mediator;
            }
            public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
            {
                var user = await _userManager.FindByEmailAsync(request.email.Trim().ToLower());
                GenerateToken.Response result = null;

                if (user != null && !user.TwoFactorEnabled)
                {

                    result = await _mediator.Send(new GenerateToken.Command(user));
                }

                return new Response(user.Email, user.TwoFactorEnabled, result);
            }
        }
        public record Response(string email, bool isTwoFactor, GenerateToken.Response result);

        public class CommandValidator : AbstractValidator<Command>
        {
            private readonly UserManager<User> _userManager;
            private readonly ICaptchaService _captchaService;
            public CommandValidator(UserManager<User> userManager, ICaptchaService captchaService)
            {
                _userManager = userManager;
                _captchaService = captchaService;
                RuleLevelCascadeMode = CascadeMode.Stop;

                RuleFor(user => user.captchaToken)
                    .NotEmpty()
                    .WithMessage("Captcha is required")
                    .Must((token) => _captchaService.VerifyAsync(token).GetAwaiter().GetResult())
                    .WithMessage("Captcha verification failed");

                RuleFor(command => command.email)
                    .NotEmpty().WithMessage("Email is required");

                RuleFor(command => command.password)
                    .NotEmpty().WithMessage("Password is required");

                RuleFor(command => command)
                    .Must((command, cancellationToken) =>
                        {
                            var user = _userManager.FindByEmailAsync(command.email.Trim().ToLower()).GetAwaiter().GetResult();
                            return user != null && !_userManager.IsLockedOutAsync(user).GetAwaiter().GetResult();
                        })
                    .WithMessage("Account is temporarily locked due to too many failed attempts. Try again later.")
                    .Must((command, cancellationToken) =>
                        {
                            var user = _userManager.FindByEmailAsync(command.email.Trim().ToLower()).GetAwaiter().GetResult();
                            var isValid = _userManager.CheckPasswordAsync(user, command.password).GetAwaiter().GetResult();

                            if (isValid)
                                _userManager.ResetAccessFailedCountAsync(user).GetAwaiter().GetResult();
                            else
                                _userManager.AccessFailedAsync(user).GetAwaiter().GetResult();

                            return isValid;
                        })
                    .WithMessage("Invalid email or password.");
            }
        }
    }
}
