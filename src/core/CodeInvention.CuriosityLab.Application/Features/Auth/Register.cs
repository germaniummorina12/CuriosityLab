using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using CodeInvention.CuriosityLab.Application.Notifications;
using CodeInvention.CuriosityLab.Domain.Entities;
using CodeInvention.CuriosityLab.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace CodeInvention.CuriosityLab.Application.Features.Auth
{
    public class Register
    {
        public record Command(string name, string email, int? age, string password, string city, string street, string postalCode, string captchaToken) : IRequest
        {
            public User ToEntity()
            {
                var user = new User
                {
                    Name = name,
                    Age = age,
                    Email = email,
                    UserName = email,
                    CreatedAt = DateTime.UtcNow,
                    Contacts =
                    {
                        new Contact
                        {
                            ContactTypeId = (int)ContactTypeEnum.Email,
                            Value = email
                        }
                    },
                    Addresses =
                    {
                        new Address
                        {
                            City = city,
                            Street = street,
                            PostalCode = postalCode
                        }
                    }
                };

                return user;
            }
        }

        public class CommandHandler : IRequestHandler<Command>
        {
            private readonly IApplicationDbContext _context;
            private UserManager<User> _userManager;
            private IMediator _mediator;
            public CommandHandler(UserManager<User> userManager, IMediator mediator, IApplicationDbContext context)
            {
                _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
                _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
                _context = context ?? throw new ArgumentNullException(nameof(context));
            }

            public async Task Handle(Command request, CancellationToken cancellationToken)
            {
                var user = request.ToEntity();
                var createUserResult = await _userManager.CreateAsync(user, request.password);
                if (createUserResult.Succeeded)
                {
                    var confirmationToken = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    _context.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = (int)RoleEnum.User });
                    await _context.SaveChangesAsync(cancellationToken);
                    await _mediator.Send(new GenerateUserClaim.Command(user.Id));
                    await _mediator.Publish(new SendEmailConfirmation.Notification(user.Email, confirmationToken), cancellationToken);
                }

            }
        }
        public class CommandValidator : AbstractValidator<Command>
        {
            private readonly IApplicationDbContext _context;
            private readonly ICaptchaService _captchaService;
            private readonly UserManager<User> _userManager;
            public CommandValidator(IApplicationDbContext context, ICaptchaService captchaService, UserManager<User> userManager)
            {
                _context = context;
                _captchaService = captchaService;
                _userManager = userManager;
                RuleLevelCascadeMode = CascadeMode.Stop;
                //ClassLevelCascadeMode = CascadeMode.Stop;

                RuleFor(user => user.captchaToken)
                    .NotEmpty()
                    .WithMessage("Captcha is required")
                    .Must((token) => _captchaService.VerifyAsync(token).GetAwaiter().GetResult())
                    .WithMessage("Captcha verification failed");

                RuleFor(user => user.name)
                    .NotEmpty()
                    .WithMessage("Name is Required");

                RuleFor(user => user.email)
                   .NotEmpty()
                   .WithMessage("Email is Required")
                   .EmailAddress()
                   .WithMessage("Email is not valid")
                   .Must((email) =>
                   {
                       return !_context.Contacts.Any(u => u.Value == email && u.ContactTypeId == (int)ContactTypeEnum.Email);
                   })
                   .WithMessage("This email is used for another account");

                var passwordErrors = new List<string>();

                RuleFor(user => user.password)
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
