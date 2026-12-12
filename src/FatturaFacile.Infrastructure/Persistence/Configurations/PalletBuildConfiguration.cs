// <copyright file="PalletBuildConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps consolidated pallets.
/// </summary>
public sealed class PalletBuildConfiguration : IEntityTypeConfiguration<PalletBuild>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<PalletBuild> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_pallet_builds");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.WarehouseId).IsRequired();
        _ = builder.Property(e => e.LoadUnitId).IsRequired();
        _ = builder.Property(e => e.DestinationKey).HasMaxLength(PalletBuild.DestinationKeyMaxLength).IsRequired();
        _ = builder.Property(e => e.DestinationCountry).HasMaxLength(60);
        _ = builder.Property(e => e.DestinationPostalCode).HasMaxLength(40);
        _ = builder.Property(e => e.Carrier).HasMaxLength(120);
        _ = builder.Property(e => e.ParcelsCount);
        _ = builder.Property(e => e.OrdersCount);
        _ = builder.Property(e => e.ParcelsWeightKg).HasPrecision(10, 3);
        _ = builder.Property(e => e.GrossWeightKg).HasPrecision(10, 3);
        _ = builder.Property(e => e.VolumeM3).HasPrecision(12, 5);
        _ = builder.Property(e => e.StackHeightCm).HasPrecision(8, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseId, e.Status });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
