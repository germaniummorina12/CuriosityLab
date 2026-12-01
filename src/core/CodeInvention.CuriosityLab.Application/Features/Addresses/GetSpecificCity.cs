using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.Addresses
{
    public class GetSpecificCity
    {
        public record Query(string city, int page, int size) : IRequest<Response>;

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
                    .Include(user => user.User)
                    .Where(address => address.City.ToLower() == request.city.ToLower())
                       .Select(user => new UserResponse(
                        user.User.Id,
                        user.User.Name,
                        user.User.Age,
                        user.User.Addresses
                            .Select(address => new AddressResponse(
                                address.City,
                                address.Street,
                                address.PostalCode))
                            .ToList()));

                var total = await addresses.CountAsync(cancellationToken);
                var result = await addresses.Skip(rowsToSkip)
                                   .Take(request.size)
                                   .ToListAsync(cancellationToken);

                return new Response(total, request.page, request.size, result);
            }
        }

        public record Response(int total, int page, int size, List<UserResponse> users);
        public record UserResponse(int userId, string userName, int? age, List<AddressResponse> addresses);
        public record AddressResponse(string city, string street, string postalCode);
    }
}
