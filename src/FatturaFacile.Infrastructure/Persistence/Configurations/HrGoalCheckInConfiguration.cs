// <copyright file="HrGoalCheckInConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="GoalCheckIn"/> to the hr_goal_check_ins table.</summary>
public sealed class HrGoalCheckInConfiguration : IEntityTypeConfiguration<GoalCheckIn>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GoalCheckIn> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_goal_check_ins");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.GoalId);
        _ = builder.Property(e => e.KeyResultId);
        _ = builder.Property(e => e.Value).HasPrecision(18, 4);
        _ = builder.Property(e => e.Progress).HasPrecision(5, 2);
        _ = builder.Property(e => e.Comment);
        _ = builder.Property(e => e.CheckedInBy);
        _ = builder.Property(e => e.CheckedInAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.GoalId });
    }
}
