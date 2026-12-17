// <copyright file="ProductionOrderCostConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ProductionOrderCost"/>.</summary>
public sealed class ProductionOrderCostConfiguration : IEntityTypeConfiguration<ProductionOrderCost>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ProductionOrderCost> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_production_costs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.CostType).HasMaxLength(30).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductionOrderId, e.CostType }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
