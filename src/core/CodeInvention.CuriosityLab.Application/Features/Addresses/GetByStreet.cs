using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.Addresses
{
    public class GetByStreet
    {
        public record Query(string street, int page, int size) : IRequest<Response>;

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

                var addresses = _context.Addresses
                    .AsNoTracking()
                    .Where(address => address.Street != null && address.Street.ToLower().Contains(request.street.ToLower()))
                    .Select(address => new AddressResponse(address.Id, address.City, address.Street, address.PostalCode));

                var total = await addresses.CountAsync(cancellationToken);
                var result = await addresses.Skip(rowsToSkip)
                                   .Take(request.size)
                                   .ToListAsync(cancellationToken);

                return new Response(total, request.page, request.size, result);
            }
        }
        public record Response(int total, int page, int size, List<AddressResponse> addresses);
        public record AddressResponse(int id, string? city, string? street, string? postalCode);
    }
}
