// <copyright file="PickingWaveOrderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PickingWaveOrder"/> to "picking_wave_orders".
/// </summary>
public sealed class PickingWaveOrderConfiguration : IEntityTypeConfiguration<PickingWaveOrder>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<PickingWaveOrder> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("picking_wave_orders");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.PickingWaveId);
        _ = builder.Property(e => e.SalesOrderId);
        _ = builder.Property(e => e.SequenceNo);
        _ = builder.Property(e => e.ToteBarcode).HasMaxLength(80).IsRequired();
        _ = builder.Property(e => e.CartSlotCode).HasMaxLength(50);
        _ = builder.Property(e => e.PickingCartSlotId);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PickingWave>().WithMany().HasForeignKey(e => e.PickingWaveId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.PickingWaveId, e.SequenceNo });
        _ = builder.HasIndex(e => e.SalesOrderId);
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
