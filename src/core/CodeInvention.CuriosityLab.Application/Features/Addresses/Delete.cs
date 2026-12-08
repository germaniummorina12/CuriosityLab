using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using CodeInvention.CuriosityLab.Application.Common.Exceptions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.Addresses
{
    public class Delete
    {
        public record Command(int id) : IRequest;

        public class CommandHandler : IRequestHandler<Command>
        {
            private readonly IApplicationDbContext _context;
            private readonly ICurrentUserService _currentUser;

            public CommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
            {
                _context = context;
                _currentUser = currentUser;
            }

            public async Task Handle(Command request, CancellationToken cancellationToken)
            {
                var address = await _context.Addresses.FirstOrDefaultAsync(address => address.Id == request.id);

                if (!_currentUser.IsAdmin && _currentUser.UserId != address.UserId)
                {
                    throw new ForbiddenAccessException("You are not authorized to delete this address.");
                }

                address.IsDeleted = true;
                _context.Addresses.Update(address);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
        public class CommandValidator : AbstractValidator<Command>
        {
            private readonly IApplicationDbContext _context;
            public CommandValidator(IApplicationDbContext context)
            {
                _context = context;
                RuleLevelCascadeMode = CascadeMode.Stop;

                RuleFor(address => address.id)
                    .Must((id) =>
                    {
                        return _context.Addresses.Any(address => address.Id == id);
                    })
                    .WithMessage("This address was not found!");
            }
        }
    }
}