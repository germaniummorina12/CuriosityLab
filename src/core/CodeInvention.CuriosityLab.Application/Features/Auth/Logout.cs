using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.Auth
{
    public class Logout
    {
        public record Command() : IRequest;
      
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
                var existingRefreshToken = await _context.UserRefreshTokens
                    .FirstOrDefaultAsync(t => t.Id == _currentUser.UserId, cancellationToken);

                if (existingRefreshToken != null)
                {
                    _context.UserRefreshTokens.Remove(existingRefreshToken);
                    await _context.SaveChangesAsync(cancellationToken);
                }
            }
        }
    }
}