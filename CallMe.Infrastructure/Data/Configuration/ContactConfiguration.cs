using CallMe.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CallMe.Infrastructure.Data.Configuration;

public class ContactConfiguration : IEntityTypeConfiguration<Contact>
{
    public void Configure(EntityTypeBuilder<Contact> builder)
    {
        builder.ToTable("contacts");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).ValueGeneratedNever();

        builder.Property(e => e.Cpf).HasMaxLength(11).IsRequired();
        builder.HasIndex(e => e.Cpf).IsUnique();

        builder.Property(e => e.Name).HasMaxLength(255).IsRequired();

        builder.HasOne(e => e.Address)
            .WithOne(e => e.Contact)
            .HasForeignKey<Address>(e => e.ContactId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(e => e.Emails)
            .WithOne(e => e.Contact)
            .HasForeignKey(e => e.ContactId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(e => e.Phones)
            .WithOne(e => e.Contact)
            .HasForeignKey(e => e.ContactId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
