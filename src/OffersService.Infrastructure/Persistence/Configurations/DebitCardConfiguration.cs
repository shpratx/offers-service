using OffersService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace OffersService.Infrastructure.Persistence.Configurations;

public class DebitCardConfiguration : IEntityTypeConfiguration<DebitCard>
{
    public void Configure(EntityTypeBuilder<DebitCard> builder)
    {
        builder.HasKey(d => d.Id);
        builder.HasIndex(d => d.ApplicationId);
        builder.HasQueryFilter(d => !d.IsDeleted);
    }
}
