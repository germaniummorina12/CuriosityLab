using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using CodeInvention.CuriosityLab.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CodeInvention.CuriosityLab.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddHttpClient<ICaptchaService, CaptchaService>(client =>
            {
                client.BaseAddress = new Uri("https://www.google.com/");
            });
            return services;
        }
    }
}
