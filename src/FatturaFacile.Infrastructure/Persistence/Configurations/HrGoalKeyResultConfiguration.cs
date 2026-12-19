// <copyright file="HrGoalKeyResultConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="GoalKeyResult"/> to the hr_goal_key_results table.</summary>
public sealed class HrGoalKeyResultConfiguration : IEntityTypeConfiguration<GoalKeyResult>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GoalKeyResult> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_goal_key_results");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.GoalId);
        _ = builder.Property(e => e.Metric).HasMaxLength(180).IsRequired();
        _ = builder.Property(e => e.Unit).HasMaxLength(30);
        _ = builder.Property(e => e.StartValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.TargetValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.CurrentValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.Progress).HasPrecision(5, 2);
        _ = builder.Property(e => e.SortOrder);
        _ = builder.HasIndex(e => new { e.TenantId, e.GoalId });
    }
}
