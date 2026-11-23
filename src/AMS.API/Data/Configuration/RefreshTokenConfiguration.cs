using AMS.API.Features.Identity;

using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.API.Data.Configuration;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");

        builder.Property(r => r.Id).ValueGeneratedNever();

        builder.HasKey(r => r.Id).IsClustered(false);

        builder.Property(r => r.Token).HasMaxLength(200);

        builder.HasIndex(r => r.Token).IsUnique();

        builder.Property(r => r.UserId).IsRequired();

        builder.Property(r => r.ExpiresOnUtc).IsRequired();

        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}
