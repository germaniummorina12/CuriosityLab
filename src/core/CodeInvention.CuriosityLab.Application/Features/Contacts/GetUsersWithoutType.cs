using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.Contacts
{
    public class GetUsersWithoutType
    {
        public record Query(int contactTypeId, int page, int size) : IRequest<Response>;

        public class QueryHandler : IRequestHandler<Query, Response>
        {
            private readonly IApplicationDbContext _context;
            public QueryHandler(IApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<Response> Handle(Query request, CancellationToken cancellationToken)
            {
                var rowsToSkip = request.page * request.size;

                var users = _context.Users
                    .AsNoTracking()
                    .Include(user => user.Contacts)
                    .Where(user => !user.Contacts.Any(contact =>
                        contact.ContactTypeId == request.contactTypeId))
                    .Select(user => new UserResponse(user.Id, user.Name));

                var total = await users.CountAsync(cancellationToken);
                var result = await users.Skip(rowsToSkip)
                                   .Take(request.size)
                                   .ToListAsync(cancellationToken);

                return new Response(total, request.page, request.size, result);
            }
        }
        public record Response(int total, int page, int size, List<UserResponse> users);
        public record UserResponse(int userId, string userName);
    }
}
