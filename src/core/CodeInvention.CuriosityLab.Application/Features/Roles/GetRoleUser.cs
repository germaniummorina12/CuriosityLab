using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.Roles
{
    public class GetRoleUser
    {
        public record Query(int id, int page, int size) : IRequest<Response>;

        public class QueryHandler : IRequestHandler<Query, Response>
        {
            private readonly IApplicationDbContext _context;

            public QueryHandler(IApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<Response> Handle(Query request, CancellationToken cancellationToken)
            {
                var roleExists = await _context.Roles
                    .AnyAsync(role => role.Id == request.id, cancellationToken);

                if (!roleExists)
                    throw new ArgumentException("Role doesn't exists.");

                var rowsToSkip = request.page * request.size;

                var users = _context.Users
                    .AsNoTracking()
                    .Include(t => t.UserRoles)
                    .Include(t => t.Addresses)
                    .Where(user => user.UserRoles.Any(role => role.RoleId == request.id))
                    .Select(user => new UserResponse(
                        user.Id,
                        user.Name,
                        user.Age,
                        user.Addresses
                            .Select(address => new AddressResponse(
                                address.City,
                                address.Street,
                                address.PostalCode))
                            .ToList()
                        )
                    );

                var total = await users.CountAsync(cancellationToken);
                var result = await users.Skip(rowsToSkip)
                                   .Take(request.size)
                                   .ToListAsync(cancellationToken);

                return new Response(total, request.page, request.size, result);
            }
        }
        public record Response(int total, int page, int size, List<UserResponse> users);
        public record UserResponse(int id, string name, int? age, List<AddressResponse> addresses);
        public record AddressResponse(string? city, string? street, string? postalCode);
    }
}
