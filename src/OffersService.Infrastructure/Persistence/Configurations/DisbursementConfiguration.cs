using OffersService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace OffersService.Infrastructure.Persistence.Configurations;

public class DisbursementConfiguration : IEntityTypeConfiguration<Disbursement>
{
    public void Configure(EntityTypeBuilder<Disbursement> builder)
    {
        builder.HasKey(d => d.Id);
        builder.HasIndex(d => d.ApplicationId);
        builder.HasQueryFilter(d => !d.IsDeleted);
    }
}
