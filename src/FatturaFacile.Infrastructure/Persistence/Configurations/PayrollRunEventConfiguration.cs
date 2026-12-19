// <copyright file="PayrollRunEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps the trail of the payroll runs to "payroll_run_events".</summary>
public sealed class PayrollRunEventConfiguration : IEntityTypeConfiguration<PayrollRunEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollRunEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_run_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PayrollRunId);
        _ = builder.Property(e => e.Action).HasMaxLength(40);
        _ = builder.Property(e => e.Reason).HasMaxLength(1000);
        _ = builder.Property(e => e.Totals);
        _ = builder.Property(e => e.ActorId);
        _ = builder.Property(e => e.ActorName).HasMaxLength(255);
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.PayrollRunId });
    }
}
