using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using CodeInvention.CuriosityLab.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.Contacts
{
    public class GetByUser
    {
        public record Query(int userId, int page, int size) : IRequest<Response>;

        public class QueryHandler : IRequestHandler<Query, Response>
        {
            private readonly IApplicationDbContext _context;
            private readonly ICurrentUserService _currentUser;

            public QueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
            {
                _context = context;
                _currentUser = currentUser;
            }

            public async Task<Response> Handle(Query request, CancellationToken cancellationToken)
            {
                if (!_currentUser.IsAdmin && _currentUser.UserId != request.userId)
                {
                    throw new ForbiddenAccessException("You are not authorized to view this user's contacts.");
                }

                // TODO Change this method and start from Users table
                var rowsToSkip = request.page * request.size;

                var users = _context.Users
                        .AsNoTracking()
                        .Include(user => user.Contacts)
                            .ThenInclude(user => user.ContactType)
                        .Where(user => user.Id == request.userId)
                        .Select(user => new UserResponse(user.Id,
                            user.Name,
                            user.Contacts
                            .Select(contact => new ContactResponse(contact.Id,
                                contact.ContactType.Name,
                                contact.Value))
                            .ToList()));

                var total = await users.CountAsync(cancellationToken);
                var result = await users.Skip(rowsToSkip)
                                   .Take(request.size)
                                   .ToListAsync(cancellationToken);

                return new Response(total, request.page, request.size, result);
            }
        }
        public record Response(int total, int page, int size, List<UserResponse> users);
        public record UserResponse(int id, string userName, List<ContactResponse> contacts);
        public record ContactResponse(int id, string contactType, string value);
    }
}
