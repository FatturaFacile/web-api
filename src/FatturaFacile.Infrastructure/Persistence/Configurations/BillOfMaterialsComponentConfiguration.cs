// <copyright file="BillOfMaterialsComponentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BillOfMaterialsComponent"/> to mfg_bom_components.</summary>
public sealed class BillOfMaterialsComponentConfiguration : IEntityTypeConfiguration<BillOfMaterialsComponent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BillOfMaterialsComponent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_bom_components");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BomId);
        _ = builder.Property(e => e.ComponentItemId);
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.QuantityPer).HasPrecision(18, 4);
        _ = builder.Property(e => e.Uom).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ScrapPercentage).HasPrecision(7, 2);
        _ = builder.Property(e => e.YieldPercentage).HasPrecision(5, 2);
        _ = builder.Property(e => e.IsPhantom);
        _ = builder.Property(e => e.IssueMethod).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.OperationSequence);
        _ = builder.Property(e => e.FixedScrapQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.SubstituteItemIds);
        _ = builder.Property(e => e.Notes).HasMaxLength(1000);
        _ = builder.HasIndex(e => new { e.TenantId, e.BomId });
        _ = builder.HasIndex(e => new { e.TenantId, e.ComponentItemId });
    }
}
