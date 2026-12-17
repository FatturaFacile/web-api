// <copyright file="ManufacturingMesTimeLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingMesTimeLog"/>.</summary>
public sealed class ManufacturingMesTimeLogConfiguration : IEntityTypeConfiguration<ManufacturingMesTimeLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingMesTimeLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_mes_time_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PhaseId);
        _ = builder.Property(e => e.OperatorId);
        _ = builder.Property(e => e.Category);
        _ = builder.Property(e => e.MachineAttended);
        _ = builder.Property(e => e.SuspensionReason);
        _ = builder.Property(e => e.StartedAt);
        _ = builder.Property(e => e.EndedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.PhaseId });
    }
}
