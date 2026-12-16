// <copyright file="ApportionmentRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ApportionmentRun"/> to the Laravel table "apportionment_runs".</summary>
public sealed class ApportionmentRunConfiguration : IEntityTypeConfiguration<ApportionmentRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ApportionmentRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("apportionment_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ApportionmentScheduleId);
        _ = builder.Property(e => e.PeriodKey).HasMaxLength(7).IsRequired();
        _ = builder.Property(e => e.PeriodStart);
        _ = builder.Property(e => e.PeriodEnd);
        _ = builder.Property(e => e.Status).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.TotalPool).HasPrecision(18, 4);
        _ = builder.Property(e => e.TotalAllocated).HasPrecision(18, 4);
        _ = builder.Property(e => e.TotalUnallocated).HasPrecision(18, 4);
        _ = builder.Property(e => e.WarningsJson).HasColumnName("warnings");
        _ = builder.Property(e => e.ConsolidatedAt);
        _ = builder.Property(e => e.ConsolidatedBy);
        _ = builder.Property(e => e.ReversedAt);
        _ = builder.Property(e => e.ReversedBy);
        _ = builder.Property(e => e.ReversalReason).HasMaxLength(255);
        _ = builder.HasIndex(e => e.ApportionmentScheduleId);
        _ = builder.HasIndex(e => new { e.TenantId, e.PeriodKey, e.Status });
    }
}
