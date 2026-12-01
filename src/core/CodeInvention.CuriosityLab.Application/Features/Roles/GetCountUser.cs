using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.Roles
{
    public class GetCountUser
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

                var roles = _context.Roles
                    .AsNoTracking()
                    .Include(userRole => userRole.UserRoles)
                    .Select(role =>
                        new RoleResponse(role.Name,
                            role.UserRoles.Count()));

                var total = await roles.CountAsync(cancellationToken);
                var result = await roles.Skip(rowsToSkip)
                                   .Take(request.size)
                                   .ToListAsync(cancellationToken);

                return new Response(total, request.page, request.size, result);
            }
        }
        public record Response(int total, int page, int size, List<RoleResponse> roles);
        public record RoleResponse(string role, int user);
    }
}
