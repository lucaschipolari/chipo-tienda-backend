using ChipoBackend.Domain.Entities.Marketing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChipoBackend.Infrastructure.Persistence.Configurations.Marketing;

public class NewArrivalConfiguration : IEntityTypeConfiguration<NewArrival>
{
    public void Configure(EntityTypeBuilder<NewArrival> builder)
    {
        builder.ToTable("new_arrivals", "catalog");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Brand).HasMaxLength(200);
        builder.Property(x => x.Variant).HasMaxLength(200);
        builder.Property(x => x.Blurb).HasColumnType("text");
        builder.Property(x => x.ImageUrl).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.Eta).HasMaxLength(40);
        builder.HasIndex(x => new { x.IsActive, x.DisplayOrder });
    }
}
