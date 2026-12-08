using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using CodeInvention.CuriosityLab.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.Contacts
{
    public class GetGroupedByType
    {
        public record Query(int userId, int page, int size) : IRequest<Response>;

        public class QueryHandler : IRequestHandler<Query, Response>
        {
            private readonly IApplicationDbContext _context;
            private readonly ICurrentUserService _currentUser;

            public QueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
            {
                _context = context;
                _currentUser = currentUser;
            }

            public async Task<Response> Handle(Query request, CancellationToken cancellationToken)
            {
                if (!_currentUser.IsAdmin && _currentUser.UserId != request.userId)
                {
                    throw new ForbiddenAccessException("You are not authorized to view this user's contacts.");
                }

                var rowsToSkip = request.page * request.size;

                var contacts = await _context.Contacts
                    .AsNoTracking()
                    .Where(contact => contact.UserId == request.userId)
                    .Select(contact => new
                    {
                        contact.Id,
                        TypeName = contact.ContactType.Name,
                        contact.Value
                    })
                    .ToListAsync(cancellationToken);

                var grouped = contacts
                    .GroupBy(contact => contact.TypeName)
                    .OrderBy(group => group.Key)
                    .Select(group => new TypeResponse(
                        group.Key,
                        group.Select(contact => new Item(contact.Id, contact.Value)).ToList()))
                    .ToList();

                var total = grouped.Count;
                var result = grouped.Skip(rowsToSkip)
                                   .Take(request.size)
                                   .ToList();

                return new Response(total, request.page, request.size, result);
            }
        }
        public record Item(int id, string value);

        public record Response(int total, int page, int size, List<TypeResponse> contactTypes);
        public record TypeResponse(string contactType, List<Item> contacts);
    }
}
