// <copyright file="ManufacturingMachineStateEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingMachineStateEvent"/>.</summary>
public sealed class ManufacturingMachineStateEventConfiguration : IEntityTypeConfiguration<ManufacturingMachineStateEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingMachineStateEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_machine_state_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.GatewayId);
        _ = builder.Property(e => e.MachineId);
        _ = builder.Property(e => e.EventUuid);
        _ = builder.Property(e => e.State).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.Property(e => e.ProductionOrderOperationId);
        _ = builder.Property(e => e.Payload);
        _ = builder.HasIndex(e => new { e.TenantId, e.EventUuid }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.MachineId, e.OccurredAt });
    }
}
