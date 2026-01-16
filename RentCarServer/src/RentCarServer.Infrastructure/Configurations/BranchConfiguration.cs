using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentCarServer.Domain.Branchs;

namespace RentCarServer.Infrastructure.Configurations;
internal sealed class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("Branches");
        builder.HasKey(x => x.Id);
        builder.OwnsOne(p => p.Name);
        builder.OwnsOne(p => p.Address);
        builder.OwnsOne(p => p.Contact);
    }
}
