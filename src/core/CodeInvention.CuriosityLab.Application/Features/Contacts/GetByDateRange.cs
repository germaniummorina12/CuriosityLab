using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.Contacts
{
    public class GetByDateRange
    {
        public record Query(DateTime fromDate, DateTime untilDate, int page, int size) : IRequest<Response>;

        public class QueryHandler : IRequestHandler<Query, Response>
        {
            private readonly IApplicationDbContext _context;

            public QueryHandler(IApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<Response> Handle(Query request, CancellationToken cancellationToken)
            {
                var fromUtc = DateTime.SpecifyKind(request.fromDate.Date, DateTimeKind.Utc);
                var toUtc = DateTime.SpecifyKind(request.untilDate.Date.AddDays(1), DateTimeKind.Utc);
                var rowsToSkip = request.page * request.size;

                var contacts = _context.Contacts
                    .AsNoTracking()
                    .Include(contact => contact.User)
                    .Include(contact => contact.ContactType)
                    .Where(contact => contact.CreatedAt >= fromUtc && contact.CreatedAt <= toUtc)
                    .Select(contact => new ContactResponse(contact.Id,
                        contact.User.Id,
                        contact.User.Name,
                        contact.ContactType.Name,
                        contact.Value));

                var total = await contacts.CountAsync(cancellationToken);
                var result = await contacts.Skip(rowsToSkip)
                                   .Take(request.size)
                                   .ToListAsync(cancellationToken);

                return new Response(total, request.page, request.size, result);
            }
        }
        public record Response(int total, int page, int size, List<ContactResponse> contacts);
        public record ContactResponse(int id, int userId, string userName, string contactTypeName, string value);
    }
}
