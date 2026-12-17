// <copyright file="ManufacturingBomCoProductConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingBomCoProduct"/>.</summary>
public sealed class ManufacturingBomCoProductConfiguration : IEntityTypeConfiguration<ManufacturingBomCoProduct>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingBomCoProduct> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_bom_co_products");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BomId);
        _ = builder.Property(e => e.ProductItemId);
        _ = builder.Property(e => e.ProductType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.OutputRatioQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.CostAllocationPercentage).HasPrecision(6, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.BomId, e.ProductItemId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
