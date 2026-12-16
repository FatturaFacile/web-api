// <copyright file="BillOfMaterialsConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BillOfMaterials"/> to mfg_boms.</summary>
public sealed class BillOfMaterialsConfiguration : IEntityTypeConfiguration<BillOfMaterials>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BillOfMaterials> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_boms");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BomNumber).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.Revision).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.BomType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Uom).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(5000);
        _ = builder.Property(e => e.ItemId);
        _ = builder.Property(e => e.Version);
        _ = builder.Property(e => e.BaseQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.EffectiveFrom);
        _ = builder.Property(e => e.EffectiveTo);
        _ = builder.Property(e => e.IsLocked);
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.Property(e => e.SupersedesBomId);
        _ = builder.Property(e => e.EngineeringChangeOrderId);
        _ = builder.HasIndex(e => new { e.TenantId, e.BomNumber, e.Revision }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.ItemId, e.Status });
    }
}
