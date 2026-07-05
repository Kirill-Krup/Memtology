using Memtology.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Memtology.Data.Configuration;

public class UserMemeCollectionConfiguration : IEntityTypeConfiguration<UserMemeCollection>
{
    public void Configure(EntityTypeBuilder<UserMemeCollection> builder)
    {
        builder.HasMany(c => c.Cards)
            .WithMany(m => m.Collections)
            .UsingEntity(j => j.ToTable("CollectionMemeCards"));

        builder.HasOne(c => c.Owner)
            .WithMany(u => u.Collections)
            .HasForeignKey(c => c.UserId);
    }
}