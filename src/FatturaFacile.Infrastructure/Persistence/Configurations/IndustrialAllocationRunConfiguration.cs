// <copyright file="IndustrialAllocationRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="IndustrialAllocationRun"/> to the Laravel table "cost_allocation_cascade_runs".</summary>
public sealed class IndustrialAllocationRunConfiguration : IEntityTypeConfiguration<IndustrialAllocationRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<IndustrialAllocationRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cost_allocation_cascade_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PeriodYear);
        _ = builder.Property(e => e.PeriodMonth);
        _ = builder.Property(e => e.AccountingStandard).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.AllocationMethod).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.StepDownAllocationsJson).HasColumnName("step_down_allocations_json");
        _ = builder.Property(e => e.ImputedAdjustmentsJson).HasColumnName("kalkulatorische_adjustments_json");
        _ = builder.Property(e => e.JournalEntriesJson).HasColumnName("analytical_journal_entries_json");
        _ = builder.Property(e => e.ExecutedBy);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.Property(e => e.ClosedKey).HasMaxLength(40);
        _ = builder.HasIndex(e => new { e.TenantId, e.PeriodYear, e.PeriodMonth });
        _ = builder.HasIndex(e => new { e.TenantId, e.ClosedKey }).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
