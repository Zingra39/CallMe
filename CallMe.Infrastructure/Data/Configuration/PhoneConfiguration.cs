using CallMe.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CallMe.Infrastructure.Data.Configuration;

public class PhoneConfiguration : IEntityTypeConfiguration<Phone>
{
    public void Configure(EntityTypeBuilder<Phone> builder)
    {
        builder.ToTable("phones");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id).ValueGeneratedNever();

        builder.Property(t => t.Number).HasMaxLength(150).IsRequired();
        builder.HasIndex(t => t.Number).IsUnique();

        builder.Property(t => t.Type).HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(t => t.IsPrimary).IsRequired();

        builder.Property(t => t.CreatedAt).IsRequired();
    }
}
