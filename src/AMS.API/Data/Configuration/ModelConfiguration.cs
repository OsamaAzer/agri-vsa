using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.API.Data.Configuration;

public class ModelConfiguration : IEntityTypeConfiguration<Model>
{
    public void Configure(EntityTypeBuilder<Model> builder)
    {
        builder.ToTable("Models");

        builder.Property(m => m.Id).ValueGeneratedNever();

        builder.HasKey(m => m.Id).IsClustered(false);

        builder.Property(m => m.Name).HasMaxLength(50).IsRequired();

        builder.HasIndex(m => m.Name).IsUnique();

        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}
