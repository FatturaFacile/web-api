// <copyright file="PalletBuildParcelConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the parcels of consolidated pallets.
/// </summary>
public sealed class PalletBuildParcelConfiguration : IEntityTypeConfiguration<PalletBuildParcel>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<PalletBuildParcel> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_pallet_build_parcels");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.PalletBuildId).IsRequired();
        _ = builder.Property(e => e.ShipmentParcelId).IsRequired();
        _ = builder.Property(e => e.SalesOrderId).IsRequired();
        _ = builder.Property(e => e.LayerNumber);
        _ = builder.Property(e => e.Position);
        _ = builder.Property(e => e.WeightKg).HasPrecision(10, 3);
        _ = builder.Property(e => e.VolumeM3).HasPrecision(12, 5);
        _ = builder.Property(e => e.IsStackable);
        _ = builder.HasOne<PalletBuild>().WithMany().HasForeignKey(e => e.PalletBuildId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.ShipmentParcelId);
    }
}
