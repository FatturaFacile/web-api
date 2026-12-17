// <copyright file="ManufacturingMesOeeSnapshotConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingMesOeeSnapshot"/>.</summary>
public sealed class ManufacturingMesOeeSnapshotConfiguration : IEntityTypeConfiguration<ManufacturingMesOeeSnapshot>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingMesOeeSnapshot> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_mes_oee_snapshots");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.MachineId);
        _ = builder.Property(e => e.ProductionOrderOperationId);
        _ = builder.Property(e => e.Scope).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.ScopeKey).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.Revision).IsConcurrencyToken();
        _ = builder.Property(e => e.PolicyVersion);
        _ = builder.Property(e => e.Metrics).IsRequired();
        _ = builder.Property(e => e.AsOfEventTime);
        _ = builder.HasIndex(e => new { e.TenantId, e.MachineId, e.Scope, e.ScopeKey }).IsUnique();
    }
}
