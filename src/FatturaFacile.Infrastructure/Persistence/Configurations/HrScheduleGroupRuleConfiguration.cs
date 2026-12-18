// <copyright file="HrScheduleGroupRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ScheduleGroupRule"/> to the hr_schedule_group_rules table.</summary>
public sealed class HrScheduleGroupRuleConfiguration : IEntityTypeConfiguration<ScheduleGroupRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ScheduleGroupRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_schedule_group_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ScheduleGroupId);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ToleranceBeforeMinutes);
        _ = builder.Property(e => e.ToleranceAfterMinutes);
        _ = builder.Property(e => e.RoundingMinutes);
        _ = builder.Property(e => e.RoundingMode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.NightAllowancePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.SundayAllowancePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.HolidayAllowancePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.DailyAllowanceAmount).HasPrecision(12, 2);
        _ = builder.Property(e => e.DailyAllowanceMinimumMinutes);
        _ = builder.Property(e => e.CreatedByUserId);
        _ = builder.HasIndex(e => new { e.ScheduleGroupId, e.ValidFrom }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
