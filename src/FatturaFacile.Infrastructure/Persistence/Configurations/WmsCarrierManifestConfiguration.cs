// <copyright file="WmsCarrierManifestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps carrier manifests.
/// </summary>
public sealed class WmsCarrierManifestConfiguration : IEntityTypeConfiguration<WmsCarrierManifest>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<WmsCarrierManifest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_carrier_manifests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.WarehouseId);
        _ = builder.Property(e => e.ShippingCarrierId);
        _ = builder.Property(e => e.ManifestNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ManifestDate);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ShipmentsCount);
        _ = builder.Property(e => e.ParcelsCount);
        _ = builder.Property(e => e.TotalWeightKg).HasPrecision(14, 3);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.Property(e => e.ClosedBy);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ManifestNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseId, e.ShippingCarrierId });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
