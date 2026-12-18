// <copyright file="PrjEvmAlertStateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjEvmAlertState"/>.</summary>
public sealed class PrjEvmAlertStateConfiguration : IEntityTypeConfiguration<PrjEvmAlertState>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjEvmAlertState> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_evm_alert_states");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.WbsNodeId);
        _ = builder.Property(e => e.Metric).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.NodeKey).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Severity).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.MetricValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.Threshold).HasPrecision(18, 4);
        _ = builder.Property(e => e.IsOpen);
        _ = builder.Property(e => e.OpenedAt);
        _ = builder.Property(e => e.ResolvedAt);
        _ = builder.Property(e => e.LastNotifiedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId, e.NodeKey, e.Metric }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
