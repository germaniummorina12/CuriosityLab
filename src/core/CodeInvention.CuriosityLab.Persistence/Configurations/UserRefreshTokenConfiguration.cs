using CodeInvention.CuriosityLab.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeInvention.CuriosityLab.Persistence.Configurations
{
    public class UserRefreshTokenConfiguration : IEntityTypeConfiguration<UserRefreshToken>
    {
        public void Configure(EntityTypeBuilder<UserRefreshToken> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Token)
                .IsRequired();

            builder.Property(x => x.ExpiresOn)
                .IsRequired();

            Relationships(builder);

            builder.ToTable("UserRefreshTokens");
        }

        private void Relationships(EntityTypeBuilder<UserRefreshToken> builder)
        {
            builder.HasOne(x => x.User)
                .WithOne(x => x.UserRefreshToken)
                .HasForeignKey<UserRefreshToken>(x => x.Id)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
