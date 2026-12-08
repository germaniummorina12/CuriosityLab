using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using CodeInvention.CuriosityLab.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.Addresses
{
    public class GetAllById
    {
        public record Query(int id, int page, int size) : IRequest<Response>;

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
                if (!_currentUser.IsAdmin && _currentUser.UserId != request.id)
                {
                    throw new ForbiddenAccessException("You are not authorized to view this user's addresses.");
                }

                var rowsToSkip = request.page * request.size;

                var addresses = _context.Addresses
                    .AsNoTracking()
                    .Where(address => address.UserId == request.id)
                    .Select(address => new AddressResponse(address.Id, address.City, address.Street, address.PostalCode));

                var total = await addresses.CountAsync(cancellationToken);
                var result = await addresses.Skip(rowsToSkip)
                                   .Take(request.size)
                                   .ToListAsync(cancellationToken);

                return new Response(total, request.page, request.size, result);
            }
        }

        public record Response(int total, int page, int size, List<AddressResponse> addresses);
        public record AddressResponse(int id, string city, string street, string postalCode);
    }
}
