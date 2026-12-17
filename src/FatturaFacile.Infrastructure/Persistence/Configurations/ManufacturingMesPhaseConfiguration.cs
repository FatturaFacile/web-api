// <copyright file="ManufacturingMesPhaseConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingMesPhase"/>.</summary>
public sealed class ManufacturingMesPhaseConfiguration : IEntityTypeConfiguration<ManufacturingMesPhase>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingMesPhase> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_mes_phases");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ProductionOrderId);
        _ = builder.Property(e => e.ProductionOrderOperationId);
        _ = builder.Property(e => e.WorkCenterId);
        _ = builder.Property(e => e.MachineId);
        _ = builder.Property(e => e.OperatorId);
        _ = builder.Property(e => e.Status);
        _ = builder.Property(e => e.ResumeTo);
        _ = builder.Property(e => e.MachineMode);
        _ = builder.Property(e => e.Version).IsConcurrencyToken();
        _ = builder.Property(e => e.TakenOverAt);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.Property(e => e.ConfirmationId);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductionOrderOperationId }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.WorkCenterId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.OperatorId, e.Status });
    }
}
