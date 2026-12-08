using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using CodeInvention.CuriosityLab.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.Contacts
{
    public class GetById
    {
        public record Query(int id) : IRequest<Response>;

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
                var contact = await _context.Contacts
                    .Include(contact => contact.User)
                    .Include(contact => contact.ContactType)
                    .FirstOrDefaultAsync(contact => contact.Id == request.id);

                if (contact == null)
                {
                    throw new ArgumentException("Contact not found!");
                }

                if (!_currentUser.IsAdmin && _currentUser.UserId != contact.UserId)
                {
                    throw new ForbiddenAccessException("You are not authorized to view this contact.");
                }

                return new Response(contact.Id, contact.User.Name, contact.ContactType.Name, contact.Value);
            }
        }
        public record Response(int id, string userName, string contactType, string value);
    }
}
