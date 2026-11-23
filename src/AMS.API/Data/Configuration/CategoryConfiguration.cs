using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.API.Data.Configuration;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");

        builder.HasKey(c => c.Id).IsClustered(false);

        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.Name)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(c => c.Name).IsUnique();

        builder.Property(c => c.Type)
            .HasConversion<string>();

        builder.HasMany(c => c.Models)
            .WithOne(m => m.Category)
            .HasForeignKey(m => m.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(c => c.Models)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}
