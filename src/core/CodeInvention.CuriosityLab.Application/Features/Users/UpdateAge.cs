using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using CodeInvention.CuriosityLab.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.Users
{
    public class UpdateAge
    {
        public record Command(int id, int? age) : IRequest;
        public class CommandHandler : IRequestHandler<Command>
        {
            private readonly IApplicationDbContext _context;
            private readonly ICurrentUserService _currentUser;

            public CommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
            {
                _context = context ?? throw new ArgumentNullException(nameof(context));
                _currentUser = currentUser;
            }

            public async Task Handle(Command request, CancellationToken cancellationToken)
            {
                if (!_currentUser.IsAdmin && _currentUser.UserId != request.id)
                {
                    throw new ForbiddenAccessException("You are not authorized to update this user's age.");
                }

                var user = await _context.Users.FirstOrDefaultAsync(user => user.Id == request.id);

                if (user == null)
                {
                    throw new ArgumentException("User doesn't exists.", nameof(user));
                }

                user.Age = request.age;
                user.UpdatedAt = DateTime.UtcNow;

                _context.Users.Update(user);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}