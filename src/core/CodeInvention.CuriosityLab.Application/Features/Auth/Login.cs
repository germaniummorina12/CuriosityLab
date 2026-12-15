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
                var user = await _userManager.FindByEmailAsync(request.email.Trim());

                var result = await _mediator.Send(new GenerateToken.Command(user));

                return new Response(user.Email, result);
            }
        }
        public record Response(string email, GenerateToken.Response result);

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
                            var user = _userManager.FindByEmailAsync(command.email.Trim()).GetAwaiter().GetResult();
                            if (user == null) return false;
                            return _userManager.CheckPasswordAsync(user, command.password).GetAwaiter().GetResult();
                        })
                    .WithMessage("Invalid email or password.");
            }
        }
    }
}
