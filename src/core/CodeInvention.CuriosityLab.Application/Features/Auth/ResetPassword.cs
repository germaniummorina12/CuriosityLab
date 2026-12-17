using CodeInvention.CuriosityLab.Domain.Entities;
using FluentValidation;
using FluentValidation.Validators;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace CodeInvention.CuriosityLab.Application.Features.Auth
{
    public class ResetPassword
    {
        public record Command(string email, string token, string password) : IRequest;
        public class CommandHandler : IRequestHandler<Command>
        {
            private readonly UserManager<User> _userManager;
            public CommandHandler(UserManager<User> userManager)
            {
                _userManager = userManager;
            }
            public async Task Handle(Command request, CancellationToken cancellationToken)
            {
                var user = await _userManager.FindByEmailAsync(request.email.Trim());

                var result = await _userManager.ResetPasswordAsync(user, request.token, request.password);

                if (!result.Succeeded)
                    throw new Exception("Token has expired");
            }
        }

        public class CommandValidator : AbstractValidator<Command>
        {
            private readonly UserManager<User> _userManager;
            public CommandValidator(UserManager<User> userManager)
            {
                _userManager = userManager;
                RuleLevelCascadeMode = CascadeMode.Stop;

                RuleFor(x => x.email)
                    .NotEmpty()
                    .WithMessage("This field is required!")
                    .EmailAddress(EmailValidationMode.AspNetCoreCompatible)
                    .WithMessage("Need to provide a valid email address")
                    .Must((email) =>
                    {
                        return _userManager.Users.Any(x => x.Email.ToLower() == email.ToLower());
                    })
                    .WithMessage("This account can not be found");

                RuleFor(x => x.token)
                    .NotEmpty()
                    .WithMessage("This field is required");

                var passwordErrors = new List<string>();

                RuleFor(x => x.password)
                    .NotEmpty()
                    .WithMessage("Password is Required")
                    .Must((password) =>
                    {
                        passwordErrors = _userManager.PasswordValidators
                            .Select(validator => validator.ValidateAsync(_userManager, null, password).GetAwaiter().GetResult())
                            .Where(result => !result.Succeeded)
                            .SelectMany(result => result.Errors)
                            .Select(error => error.Description)
                            .ToList();

                        return passwordErrors.Count == 0;
                    })
                    .WithMessage(_ => string.Join(" ", passwordErrors));
            }
        }
    }
}
