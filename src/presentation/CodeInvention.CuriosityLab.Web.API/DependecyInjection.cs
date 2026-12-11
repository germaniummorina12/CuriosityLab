using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using CodeInvention.CuriosityLab.Application.Common.Helpers;
using CodeInvention.CuriosityLab.Persistence;
using CodeInvention.CuriosityLab.Web.API.Middlewares;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Text;

namespace CodeInvention.CuriosityLab.Web.API
{
    public static class DependecyInjection
    {
        //Cros Origin Resouce Sharing - Server can explicity allow some cross-origin requests while rejecting others
        private const string CORS_POLICY_NAME = "ArchitectureTestingCORS";
        public static IServiceCollection AddPresentation(this IServiceCollection services, IConfiguration configuration)
        {


            //Swagger Configuration
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "Architecture Testing"
                });
                options.AddSecurityDefinition(name: "Bearer", securityScheme: new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Description = "Enter the Bearer Authorization string as following: `Bearer Generated-JWT-Token`",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                //Specifing that the Bearer token must be included in the header for API calls
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Name = "Bearer",
                            In = ParameterLocation.Header,
                            Reference = new OpenApiReference
                            {
                                Id = "Bearer",
                                Type = ReferenceType.SecurityScheme
                            }
                        },
                        new List<string>()
                    }
                });

                options.CustomSchemaIds(s => s.FullName.Replace("+", "."));
            });

            //Configures Identity options for user management as below (allowed chars for usernames, setting lockout options for failed login attempts, etc)
            services.Configure<IdentityOptions>(options =>
            {
                options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
                options.User.RequireUniqueEmail = true;
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
            });

            //Suppresing the automatic model state validation filter to allow customer handling of model state validation errors
            services.Configure<ApiBehaviorOptions>(config =>
            {
                config.SuppressModelStateInvalidFilter = true;
            });

            var allowedOrigins = configuration.GetSection("AllowedOrigins").Get<string[]>();

            //Adds and Configure CORS Policies
            services.AddCors(options =>
            {
                //CROS Policy - Allowing specific origins, credentials, methods and headers
                options.AddPolicy(CORS_POLICY_NAME, policy =>
                {
                    policy.WithOrigins(allowedOrigins);
                    policy.AllowCredentials();
                    policy.AllowAnyMethod();
                    policy.AllowAnyHeader();
                });
            });

            //Configure authentication with JWT Bearer tokens
            services.AddAuthentication(options =>
            {
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;

                //Specifies parameters for validating JWT tokens, including the audience, issuer, etc
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidAudiences = allowedOrigins,
                    ValidIssuer = configuration["Authentication:Issuer"],
                    ValidateAudience = true,
                    ValidateIssuer = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("40b32904-bc06-4c78-86bf-ad85ce694198")),
                    ClockSkew = TimeSpan.Zero

                };
                //The event handling for JWT Bearer token processing (extracting tokens from query strings for specific paths)
                //options.Events = new JwtBearerEvents
                //{
                //    OnMessageReceived = context =>
                //    {
                //        var accessToken = context.Request.Query["access_token"];

                //        // If the request is for our hub...
                //        var path = context.HttpContext.Request.Path;
                //        if (!string.IsNullOrEmpty(accessToken) &&
                //            (path.StartsWithSegments("/hub")))
                //        {
                //            // Read the token out of the query string
                //            context.Token = accessToken;
                //        }
                //        return Task.CompletedTask;
                //    }
                //};
            });

            //Adds the in-memory distributed cache for storing data in memory during the lifetime of the application
            services.AddDistributedMemoryCache();

            //Configures options for handling form data, setting limits for value length, etc
            services.Configure<FormOptions>(options =>
            {
                options.ValueLengthLimit = int.MaxValue;
                options.MultipartBodyLengthLimit = int.MaxValue;
                options.MemoryBufferThreshold = int.MaxValue;
            });

            //services.AddSignalR();
            services.AddHttpContextAccessor();
            return services;
        }
        public static WebApplication UsePresentation(this WebApplication app)
        {
            app.UseMiddleware<ExceptionMiddleware>();

            if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
            {
                app.UseSwagger(options =>
                {
                    options.SerializeAsV2 = true;
                });
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
                    options.RoutePrefix = string.Empty;
                    options.DocExpansion(DocExpansion.None);
                    options.DefaultModelsExpandDepth(-1);
                });
            }

            using (var scope = app.Services.CreateScope())
            {
                var initializer = scope.ServiceProvider.GetRequiredService<ApplicationDbContextInitializer>();
                var context = (ApplicationDbContext)scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
                initializer.Initialize(context);
            }

            //Configure Helpers
            UserHelper.Configure(app.Services.GetRequiredService<IHttpContextAccessor>());

            //Configure the application to use the specified CORS policy
            app.UseCors(CORS_POLICY_NAME);
            return app;
        }
    }
}
