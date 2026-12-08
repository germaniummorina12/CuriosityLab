using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using CodeInvention.CuriosityLab.Domain.Entities;
using CodeInvention.CuriosityLab.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CodeInvention.CuriosityLab.Application.Features.Auth
{
    public class Login
    {
        public record Command(string email, string password) : IRequest<Response>;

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

                string loginId = Guid.NewGuid().ToString();

                var result = await _mediator.Send(new GenerateToken.Command(user));

                return new Response(user.Email, loginId, result);
            }
        }
        public record Response(string email, string loginId, GenerateToken.Response result);

        public class CommandValidator : AbstractValidator<Command>
        {
            private readonly UserManager<User> _userManager;
            public CommandValidator(UserManager<User> userManager)
            {
                _userManager = userManager;
                RuleLevelCascadeMode = CascadeMode.Stop;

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
