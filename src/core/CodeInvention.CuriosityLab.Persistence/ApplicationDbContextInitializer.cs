using CodeInvention.CuriosityLab.Common.Extensions;
using CodeInvention.CuriosityLab.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CodeInvention.CuriosityLab.Persistence
{
    public class ApplicationDbContextInitializer
    {
        public void Initialize(ApplicationDbContext context)
        {
            context.Database.Migrate();

            Seed(context);
        }

        private void Seed(ApplicationDbContext context)
        {
            SeedContactTypes(context);
            SeedRoles(context);
            SeedTemplates(context);
            SeedUsers(context);
            SeedUserRole(context);
            SeedUserClaims(context);
        }

        private void SeedContactTypes(ApplicationDbContext context)
        {
            if (!context.ContactTypes.Any())
            {
                var contactTypes = ReadJson("contactTypes.json").Deserialize<IEnumerable<ContactType>>();
                context.ContactTypes.AddRange(contactTypes);
                context.SaveChanges();
            }
        }

        private void SeedUsers(ApplicationDbContext context)
        {
            if (!context.Users.Any())
            {
                var users = ReadJson("users.json").Deserialize<IEnumerable<User>>();
                context.Users.AddRange(users);
                context.SaveChanges();
            }
        }

        private void SeedRoles(ApplicationDbContext context)
        {
            if (!context.Roles.Any())
            {
                var roles = ReadJson("roles.json").Deserialize<IEnumerable<Role>>();
                context.Roles.AddRange(roles);
                context.SaveChanges();
            }
        }

        private void SeedTemplates(ApplicationDbContext context)
        {
            if (!context.Templates.Any())
            {
                var templates = ReadJson("templates.json").Deserialize<IEnumerable<Template>>();
                context.Templates.AddRange(templates);
                context.SaveChanges();
            }
        }

        private void SeedUserRole(ApplicationDbContext context)
        {
            if (!context.UserRoles.Any())
            {
                var userRoles = ReadJson("userRoles.json").Deserialize<IEnumerable<UserRole>>();
                context.UserRoles.AddRange(userRoles);
                context.SaveChanges();
            }
        }

        private void SeedUserClaims(ApplicationDbContext context)
        {
            if (!context.UserClaims.Any())
            {
                var userClaims = ReadJson("userClaims.json").Deserialize<IEnumerable<IdentityUserClaim<int>>>();
                context.UserClaims.AddRange(userClaims);
                context.SaveChanges();
            }
        }

        private string ReadJson(string fileName)
        {
            var assembly = typeof(ApplicationDbContext).Assembly;

            var resources = assembly.GetManifestResourceNames();

            using (Stream strem = assembly.GetManifestResourceStream(resources.First(x => x.Contains(fileName))))
            {
                using (StreamReader sr = new StreamReader(strem))
                {
                    var result = sr.ReadToEnd();
                    return result;
                }
            }
        }
    }
}