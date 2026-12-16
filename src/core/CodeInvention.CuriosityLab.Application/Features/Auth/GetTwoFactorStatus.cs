using CodeInvention.CuriosityLab.Application.Common.Helpers;
using CodeInvention.CuriosityLab.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace CodeInvention.CuriosityLab.Application.Features.Auth
{
    public class GetTwoFactorStatus
    {
        public record Query() : IRequest<Response>;

        public class QueryHandler : IRequestHandler<Query, Response>
        {
            private readonly UserManager<User> _userManager;

            public QueryHandler(UserManager<User> userManager)
            {
                _userManager = userManager;
            }

            public async Task<Response> Handle(Query request, CancellationToken cancellationToken)
            {
                var user = await _userManager.FindByIdAsync(UserHelper.GetUserId().ToString());

                return new Response(user.TwoFactorEnabled);
            }
        }
        public record Response(bool isTwoFactorEnabled);
    }
}
