using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.Roles
{
    public class GetRoleByName
    {
        public record Query(string input, int page, int size) : IRequest<Response>;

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
                    .Where(role => role.Name.ToLower().Contains(request.input.ToLower()))
                    .Select(role => new RoleResponse(role.Id, role.Name));

                var total = await roles.CountAsync(cancellationToken);
                var result = await roles.Skip(rowsToSkip)
                                   .Take(request.size)
                                   .ToListAsync(cancellationToken);

                return new Response(total, request.page, request.size, result);
            }
        }
        public record Response(int total, int page, int size, List<RoleResponse> roles);
        public record RoleResponse(int id, string name);
    }
}
