// <copyright file="ManufacturingMachineReadingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingMachineReading"/>.</summary>
public sealed class ManufacturingMachineReadingConfiguration : IEntityTypeConfiguration<ManufacturingMachineReading>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingMachineReading> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_machine_readings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.GatewayId);
        _ = builder.Property(e => e.MachineId);
        _ = builder.Property(e => e.ReadingUuid);
        _ = builder.Property(e => e.Signal).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Value).HasPrecision(19, 4);
        _ = builder.Property(e => e.Unit).HasMaxLength(12);
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.Property(e => e.ProductionOrderOperationId);
        _ = builder.Property(e => e.Payload);
        _ = builder.HasIndex(e => new { e.TenantId, e.ReadingUuid }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.MachineId, e.Signal, e.OccurredAt });
    }
}
