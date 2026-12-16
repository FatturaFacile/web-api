// <copyright file="ApportionmentRunAllocationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ApportionmentRunAllocation"/> to the Laravel table "apportionment_run_allocations".</summary>
public sealed class ApportionmentRunAllocationConfiguration : IEntityTypeConfiguration<ApportionmentRunAllocation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ApportionmentRunAllocation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("apportionment_run_allocations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ApportionmentRunId);
        _ = builder.Property(e => e.StepOrder);
        _ = builder.Property(e => e.SourceCenterId);
        _ = builder.Property(e => e.TargetCenterId);
        _ = builder.Property(e => e.DriverType).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.DriverValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.DriverTotal).HasPrecision(18, 4);
        _ = builder.Property(e => e.ShareRatio).HasPrecision(12, 8);
        _ = builder.Property(e => e.AllocatedAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.RoundingAdjustment).HasPrecision(18, 4);
        _ = builder.Property(e => e.AnalyticalEntryId);
        _ = builder.HasIndex(e => new { e.ApportionmentRunId, e.StepOrder });
        _ = builder.HasIndex(e => e.SourceCenterId);
        _ = builder.HasIndex(e => e.TargetCenterId);
    }
}
