// <copyright file="HrGoalCycleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="GoalCycle"/> to the hr_goal_cycles table.</summary>
public sealed class HrGoalCycleConfiguration : IEntityTypeConfiguration<GoalCycle>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GoalCycle> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_goal_cycles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.StartsOn);
        _ = builder.Property(e => e.EndsOn);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
