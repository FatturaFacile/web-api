// <copyright file="PackingStationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PackingStation"/> to "wms_packing_stations".
/// </summary>
public sealed class PackingStationConfiguration : IEntityTypeConfiguration<PackingStation>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<PackingStation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_packing_stations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.WarehouseId).IsRequired();
        _ = builder.Property(e => e.Code).HasMaxLength(PackingStation.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(PackingStation.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.ScaleMode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ScaleEndpoint).HasMaxLength(PackingStation.EndpointMaxLength);
        _ = builder.Property(e => e.LastScaleWeightKg).HasPrecision(10, 3);
        _ = builder.Property(e => e.LastScaleAt);
        _ = builder.Property(e => e.LabelPrinterName).HasMaxLength(PackingStation.PrinterMaxLength);
        _ = builder.Property(e => e.DocPrinterName).HasMaxLength(PackingStation.PrinterMaxLength);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(e => e.WarehouseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseId, e.IsActive });
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
