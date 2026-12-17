// <copyright file="MrpRunExecutionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MrpPlanning;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MrpRunExecution"/>.</summary>
public sealed class MrpRunExecutionConfiguration : IEntityTypeConfiguration<MrpRunExecution>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MrpRunExecution> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mrp_run_executions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RunCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.RunMode).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.PlanningHorizonDays);
        _ = builder.Property(e => e.CapacitySchedulingMode).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SchedulingDirection).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.IncludeCrossBorderCustomsLeadTime);
        _ = builder.Property(e => e.ApplySupplierShutdownCalendars);
        _ = builder.Property(e => e.StartedAt);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.ExecutionDurationMs);
        _ = builder.Property(e => e.SummaryMetrics).HasSnakeCaseJsonConversion().IsRequired();
        _ = builder.Property(e => e.ItemSignatures).HasSnakeCaseJsonConversion().IsRequired();
        _ = builder.Property(e => e.ErrorMessage).HasMaxLength(1000);
        _ = builder.HasIndex(e => new { e.TenantId, e.RunCode }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.CompletedAt });
    }
}
