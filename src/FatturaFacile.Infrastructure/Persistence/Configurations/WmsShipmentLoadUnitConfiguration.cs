// <copyright file="WmsShipmentLoadUnitConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the load units of a shipment.
/// </summary>
public sealed class WmsShipmentLoadUnitConfiguration : IEntityTypeConfiguration<WmsShipmentLoadUnit>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<WmsShipmentLoadUnit> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_shipment_load_units");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ShipmentId).IsRequired();
        _ = builder.Property(e => e.LoadUnitId).IsRequired();
        _ = builder.Property(e => e.WeightKg).HasPrecision(12, 3);
        _ = builder.Property(e => e.VolumetricWeightKg).HasPrecision(12, 3);
        _ = builder.HasOne<WmsShipment>().WithMany().HasForeignKey(e => e.ShipmentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.LoadUnitId);
    }
}
