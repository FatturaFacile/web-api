// <copyright file="LoadUnitConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="LoadUnit"/> to the Laravel table "wms_load_units". The license plate and the SSCC are unique among the live units
/// of a company, which the application checks (a soft deleted unit keeps its numbers).
/// </summary>
public sealed class LoadUnitConfiguration : IEntityTypeConfiguration<LoadUnit>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LoadUnit> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_load_units");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.WarehouseId).IsRequired();
        _ = builder.Property(e => e.BinId);
        _ = builder.Property(e => e.ParentLoadUnitId);
        _ = builder.Property(e => e.Lpn).HasMaxLength(LoadUnit.LpnMaxLength).IsRequired();
        _ = builder.Property(e => e.Sscc).HasMaxLength(LoadUnit.SsccLength);
        _ = builder.Property(e => e.ContainerType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TareWeightKg).HasPrecision(10, 3);
        _ = builder.Property(e => e.MaxWeightKg).HasPrecision(10, 3);
        _ = builder.Property(e => e.LengthCm).HasPrecision(8, 2);
        _ = builder.Property(e => e.WidthCm).HasPrecision(8, 2);
        _ = builder.Property(e => e.HeightCm).HasPrecision(8, 2);
        _ = builder.Property(e => e.SealNumber).HasMaxLength(LoadUnit.SealNumberMaxLength);
        _ = builder.Property(e => e.IsHazmat);
        _ = builder.Property(e => e.Notes);
        _ = builder.Property(e => e.SealedAt);
        _ = builder.Property(e => e.ShippedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(e => e.WarehouseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<WarehouseBin>().WithMany().HasForeignKey(e => e.BinId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.Lpn });
        _ = builder.HasIndex(e => new { e.TenantId, e.Sscc });
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.BinId });
        _ = builder.HasIndex(e => new { e.TenantId, e.ParentLoadUnitId });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
