using FloodOnlineReportingTool.Contracts.Shared;
using FloodOnlineReportingTool.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FloodOnlineReportingTool.Database.EntitiesConfiguration;

internal class FloodEventConfiguration : IEntityTypeConfiguration<FloodEvent>
{
    public void Configure(EntityTypeBuilder<FloodEvent> builder)
    {
        builder.HasKey(o => o.Id);
        // Unique constraint ensures Reference is consistent across FORT modules
        builder.HasAlternateKey(o => o.Reference);

        builder
            .Property(o => o.SendingCustomer)
            .HasDefaultValue(Customer.DorsetCouncil)
            .HasSentinel(Customer.DorsetCouncil);
    }  
};
