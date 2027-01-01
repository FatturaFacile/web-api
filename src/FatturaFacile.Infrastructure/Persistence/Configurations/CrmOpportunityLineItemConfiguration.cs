// <copyright file="CrmOpportunityLineItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmOpportunityLineItem"/> to "crm_opportunity_line_items".</summary>
public sealed class CrmOpportunityLineItemConfiguration : IEntityTypeConfiguration<CrmOpportunityLineItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmOpportunityLineItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_opportunity_line_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Description).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.UnitPrice).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalPrice).HasPrecision(18, 2);
        _ = builder.Property(e => e.DiscountPercent).HasPrecision(5, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.OpportunityId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CrmOpportunity>().WithMany().HasForeignKey(e => e.OpportunityId).OnDelete(DeleteBehavior.Cascade);
    }
}
