using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.ContactTypes
{
    public class Get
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

                var contactTypes = _context.ContactTypes
                    .AsNoTracking()
                    .Select(contactType => new ContactTypeResponse(contactType.Id, contactType.Name));

                var total = await contactTypes.CountAsync(cancellationToken);
                var result = await contactTypes.Skip(rowsToSkip)
                                   .Take(request.size)
                                   .ToListAsync(cancellationToken);

                return new Response(total, request.page, request.size, result);
            }
        }

        public record Response(int total, int page, int size, List<ContactTypeResponse> contactTypes);
        public record ContactTypeResponse(int id, string name);
    }
}
