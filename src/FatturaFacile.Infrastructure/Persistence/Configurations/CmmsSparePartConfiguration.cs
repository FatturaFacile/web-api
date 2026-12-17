// <copyright file="CmmsSparePartConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CmmsSparePart"/>.</summary>
public sealed class CmmsSparePartConfiguration : IEntityTypeConfiguration<CmmsSparePart>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CmmsSparePart> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cmms_spare_parts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AssetId).IsRequired();
        _ = builder.Property(e => e.ProductId).IsRequired();
        _ = builder.Property(e => e.WarehouseId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.RecommendedQuantity).HasPrecision(14, 4);
        _ = builder.Property(e => e.IsCritical);
        _ = builder.Property(e => e.LeadTimeDays);
        _ = builder.Property(e => e.ReorderPoint).HasPrecision(14, 4);
        _ = builder.Property(e => e.MinStock).HasPrecision(14, 4);
        _ = builder.Property(e => e.SafetyStock).HasPrecision(14, 4);
        _ = builder.Property(e => e.ReorderQuantity).HasPrecision(14, 4);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ManagedAsset>().WithMany().HasForeignKey(e => e.AssetId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AssetId, e.ProductId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductId });
    }
}
