using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.Addresses
{
    public class GetAddressesByUsers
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

                var addresses = _context.Addresses
                    .AsNoTracking()
                    .Include(user => user.User)
                    .GroupBy(address => new { address.UserId, address.User.Name })
                    .Select(g => new UserAddressCountResponse(g.Key.Name, g.Count()));

                var total = await addresses.CountAsync(cancellationToken);
                var result = await addresses.Skip(rowsToSkip)
                                   .Take(request.size)
                                   .ToListAsync(cancellationToken);

                return new Response(total, request.page, request.size, result);
            }
        }

        public record Response(int total, int page, int size, List<UserAddressCountResponse> users);
        public record UserAddressCountResponse(string userName, int addressesCount);
    }
}
