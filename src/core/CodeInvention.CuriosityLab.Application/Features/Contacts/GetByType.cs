using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.Contacts
{
    public class GetByType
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

                var contacts = _context.Contacts
                        .AsNoTracking()
                        .Include(contact => contact.User)
                        .Include(contact => contact.ContactType)
                        .Where(contact => contact.ContactTypeId == request.contactTypeId)
                        .Select(contact => new ContactResponse(contact.Id, contact.User.Name, contact.ContactType.Name, contact.Value));

                var total = await contacts.CountAsync(cancellationToken);
                var result = await contacts.Skip(rowsToSkip)
                                   .Take(request.size)
                                   .ToListAsync(cancellationToken);

                return new Response(total, request.page, request.size, result);
            }
        }
        public record Response(int total, int page, int size, List<ContactResponse> contacts);
        public record ContactResponse(int id, string userName, string contactType, string value);
    }
}
