// <copyright file="ManufacturingMachineSignalMapConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingMachineSignalMap"/>.</summary>
public sealed class ManufacturingMachineSignalMapConfiguration : IEntityTypeConfiguration<ManufacturingMachineSignalMap>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingMachineSignalMap> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_machine_signal_maps");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.MachineId);
        _ = builder.Property(e => e.GatewayId);
        _ = builder.Property(e => e.Protocol).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SourceKey).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Signal).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DataType).HasMaxLength(20);
        _ = builder.Property(e => e.WordOrder).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.ScaleFactor).HasPrecision(18, 6);
        _ = builder.Property(e => e.OffsetValue).HasPrecision(18, 6);
        _ = builder.Property(e => e.ValuePath).HasMaxLength(255);
        _ = builder.Property(e => e.StateMap).HasMaxLength(8000);
        _ = builder.Property(e => e.Unit).HasMaxLength(12);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.MachineId, e.Protocol, e.SourceKey, e.Signal }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
