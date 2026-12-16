// <copyright file="CostAllocationRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Controlling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CostAllocationRun"/> to the Laravel table "cost_allocation_runs".</summary>
public sealed class CostAllocationRunConfiguration : IEntityTypeConfiguration<CostAllocationRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CostAllocationRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cost_allocation_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.FiscalMonth);

        // Two reversals of the same run cannot both succeed, and a month holds at most one posted run.
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.TotalAllocatedAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.ExecutedBy);
        _ = builder.Property(e => e.ExecutedAt);
        _ = builder.Property(e => e.ReversedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalYear, e.FiscalMonth }).IsUnique().HasFilter("status = 'posted' AND deleted_at IS NULL");
    }
}
