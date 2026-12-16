// <copyright file="CoProductAllocationRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ManufacturingCosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CoProductAllocationRule"/>.</summary>
public sealed class CoProductAllocationRuleConfiguration : IEntityTypeConfiguration<CoProductAllocationRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CoProductAllocationRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("co_product_cost_allocation_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BomId);
        _ = builder.Property(e => e.ProductItemId);
        _ = builder.Property(e => e.ProductType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.AllocationMethod).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.OutputRatioQty).HasPrecision(18, 6);
        _ = builder.Property(e => e.UnitSalesPrice).HasPrecision(18, 6);
        _ = builder.Property(e => e.FurtherProcessingCostUnit).HasPrecision(18, 6);
        _ = builder.Property(e => e.SellingCostUnit).HasPrecision(18, 6);
        _ = builder.Property(e => e.PhysicalBasisUnit).HasPrecision(18, 6);
        _ = builder.Property(e => e.FixedPercentage).HasPrecision(18, 6);
        _ = builder.HasIndex(e => new { e.TenantId, e.BomId, e.ProductItemId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
