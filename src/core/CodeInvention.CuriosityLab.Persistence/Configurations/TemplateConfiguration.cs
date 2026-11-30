using CodeInvention.CuriosityLab.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeInvention.CuriosityLab.Persistence.Configurations
{
    public class TemplateConfiguration : IEntityTypeConfiguration<Template>
    {
        public void Configure(EntityTypeBuilder<Template> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("Id")
                .IsRequired();

            builder.Property(x => x.Name)
                .HasColumnName("Name")
                .IsRequired();

            builder.Property(x => x.Subject)
                .HasColumnName("Subject")
                .IsRequired(false);

            builder.Property(x => x.Body)
                .HasColumnName("Body")
                .IsRequired();

            builder.Property(x => x.Color)
                .HasColumnName("Color")
                .IsRequired(false);

            builder.ToTable("Templates");
        }
    }
}
