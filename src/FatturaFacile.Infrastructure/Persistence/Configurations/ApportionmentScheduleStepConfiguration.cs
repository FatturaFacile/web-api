// <copyright file="ApportionmentScheduleStepConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ApportionmentScheduleStep"/> to the Laravel table "apportionment_schedule_steps".</summary>
public sealed class ApportionmentScheduleStepConfiguration : IEntityTypeConfiguration<ApportionmentScheduleStep>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ApportionmentScheduleStep> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("apportionment_schedule_steps");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ApportionmentScheduleId);
        _ = builder.Property(e => e.StepOrder);
        _ = builder.Property(e => e.SourceCenterId);
        _ = builder.Property(e => e.AllocationDriverId);
        _ = builder.Property(e => e.DriverType).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.IncludeDescendants);
        _ = builder.Property(e => e.FixedWeightsJson);
        _ = builder.Property(e => e.TargetFilterJson);
        _ = builder.HasIndex(e => e.ApportionmentScheduleId);
        _ = builder.HasIndex(e => e.SourceCenterId);
    }
}
