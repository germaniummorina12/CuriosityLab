using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.Addresses
{
    public class GetUserNoAddress
    {
        public record Query(int page, int size) : IRequest<Response>;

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
                    .Include(user => user.Addresses)
                    .Where(user => !user.Addresses.Any())
                    .Select(user => new UserResponse(user.Id, user.Name, user.Age));

                var total = await users.CountAsync(cancellationToken);
                var result = await users.Skip(rowsToSkip)
                                   .Take(request.size)
                                   .ToListAsync(cancellationToken);

                return new Response(total, request.page, request.size, result);
            }
        }

        public record Response(int total, int page, int size, List<UserResponse> users);
        public record UserResponse(int id, string name, int? age);
    }
}
