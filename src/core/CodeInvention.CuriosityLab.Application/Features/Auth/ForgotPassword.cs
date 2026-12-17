using CodeInvention.CuriosityLab.Application.Notifications;
using CodeInvention.CuriosityLab.Domain.Entities;
using FluentValidation;
using FluentValidation.Validators;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace CodeInvention.CuriosityLab.Application.Features.Auth
{
    public class ForgotPassword
    {
        public record Command(string email) : IRequest;
        public class CommandHandler : IRequestHandler<Command>
        {
            private readonly UserManager<User> _userManager;
            private readonly IMediator _mediator;

            public CommandHandler(UserManager<User> userManager, IMediator mediator)
            {
                _userManager = userManager;
                _mediator = mediator;
            }

            public async Task Handle(Command request, CancellationToken cancellationToken)
            {
                var user = await _userManager.FindByEmailAsync(request.email.Trim());

                var resetPasswordToken = await _userManager.GeneratePasswordResetTokenAsync(user);

                await _mediator.Publish(new SendForgotPasswordEmail.Notification(user.Email, resetPasswordToken));
            }
        }

        public class CommandValidator : AbstractValidator<Command>
        {
            public CommandValidator(UserManager<User> userManager)
            {
                ClassLevelCascadeMode = CascadeMode.Stop;
                RuleLevelCascadeMode = CascadeMode.Stop;

                RuleFor(x => x.email)
                    .NotEmpty()
                    .WithMessage("Field is Required")
                    .EmailAddress(EmailValidationMode.AspNetCoreCompatible)
                    .WithMessage("Email is not valid")
                    .Must((email) =>
                    {
                        return userManager.Users.Any(x => x.Email.ToLower() == email.ToLower());
                    })
                    .WithMessage("Account is not found");
            }
        }
    }
}
