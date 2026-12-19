// <copyright file="HrGoalConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="Goal"/> to the hr_goals table.</summary>
public sealed class HrGoalConfiguration : IEntityTypeConfiguration<Goal>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Goal> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_goals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.GoalCycleId);
        _ = builder.Property(e => e.ParentGoalId);
        _ = builder.Property(e => e.Level).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.TeamId);
        _ = builder.Property(e => e.Title).HasMaxLength(180).IsRequired();
        _ = builder.Property(e => e.Description);
        _ = builder.Property(e => e.Weight).HasPrecision(6, 2);
        _ = builder.Property(e => e.DueOn);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Progress).HasPrecision(5, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.GoalCycleId });
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId });
    }
}
