using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using CodeInvention.CuriosityLab.Application.Common.Helpers;
using CodeInvention.CuriosityLab.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Application.Features.Auth
{
        public class GenerateUserClaim
        {
            public record Command(int id) : IRequest;
            public class CommandHandler : IRequestHandler<Command>
            {
                private IApplicationDbContext _context;
                private readonly UserManager<User> _userManager;

                public CommandHandler(IApplicationDbContext context, UserManager<User> userManager)
                {
                    _context = context ?? throw new ArgumentNullException(nameof(context));
                    _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
                }

                public async Task Handle(Command request, CancellationToken cancellationToken)
                {
                    var user = await _userManager.FindByIdAsync(request.id.ToString());
                    var roles = await _context.UserRoles
                        .Include(t => t.Role)
                        .Where(t => t.UserId == user.Id).ToListAsync();

                    var claims = await _userManager.GetClaimsAsync(user);
                    if (claims != null && claims.Any())
                        await _userManager.RemoveClaimsAsync(user, claims);

                    await _userManager.AddClaimsAsync(user, UserHelper.PrepareClaims(user, roles.Select(t => t.Role.Name)));

                }
            }
        }
    }
