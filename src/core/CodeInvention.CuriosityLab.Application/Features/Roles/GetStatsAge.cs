using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.Roles
{
    public class GetStatsAge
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
                    .Include(t => t.UserRoles)
                        .ThenInclude(t => t.User)
                    .Select(role =>
                        new RoleStatsResponse(
                            role.Name,
                            role.UserRoles.Where(t => t.User.Age != null).Min(t => t.User.Age),
                            role.UserRoles.Where(t => t.User.Age != null).Max(t => t.User.Age),
                            role.UserRoles.Where(t => t.User.Age != null).Average(t => t.User.Age)
                        )
                    );

                var total = await roles.CountAsync(cancellationToken);
                var result = await roles.Skip(rowsToSkip)
                                   .Take(request.size)
                                   .ToListAsync(cancellationToken);

                return new Response(total, request.page, request.size, result);
            }
        }

        public record Response(int total, int page, int size, List<RoleStatsResponse> roles);
        public record RoleStatsResponse(string role, int? minAgeUser, int? maxAgeUser, double? avgAgeUser);
    }

}
