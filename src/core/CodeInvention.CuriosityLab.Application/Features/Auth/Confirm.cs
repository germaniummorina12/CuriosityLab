using CodeInvention.CuriosityLab.Application.Notifications;
using CodeInvention.CuriosityLab.Domain.Entities;
using FluentValidation;
using FluentValidation.Validators;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace CodeInvention.CuriosityLab.Application.Features.Auth
{
    public class Confirm
    {
        public record Command(string token, string email) : IRequest;
        public class CommandHandler : IRequestHandler<Command>
        {
            private readonly UserManager<User> _userManager;
            private readonly IMediator _mediator;
            public CommandHandler(UserManager<User> userManager, IMediator mediator)
            {
                _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
                _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
            }
            public async Task Handle(Command request, CancellationToken cancellationToken)
            {
                var user = await _userManager.FindByEmailAsync(request.email.ToLower());
                var alreadyConfirmed = user.EmailConfirmed;

                var confirmEmail = await _userManager.ConfirmEmailAsync(user, request.token);

                if (!confirmEmail.Succeeded)
                    throw new Exception("The token is expired");

                if (!alreadyConfirmed)
                    await _mediator.Publish(new SendEmailNotification.Notification(user.Id, request.email, "", user.Name), cancellationToken);
            }
        }

        public class CommandValidator : AbstractValidator<Command>
        {
            public CommandValidator(UserManager<User> userManager)
            {
                ClassLevelCascadeMode = CascadeMode.Stop;
                RuleLevelCascadeMode = CascadeMode.Stop;

                RuleFor(x => x.token)
                    .NotEmpty()
                    .WithMessage("This field is required");

                RuleFor(x => x.email)
                    .NotEmpty()
                    .WithMessage("This field is required!")
                    .EmailAddress(EmailValidationMode.AspNetCoreCompatible)
                    .WithMessage("Need to provide a valid email address")
                    .Must((email) =>
                    {
                        return userManager.Users.Any(x => x.Email.ToLower() == email.ToLower());
                    })
                    .WithMessage("This account can not be found");
            }
        }
    }
}
