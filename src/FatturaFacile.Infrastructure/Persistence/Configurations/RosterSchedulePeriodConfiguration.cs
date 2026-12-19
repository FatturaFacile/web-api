// <copyright file="RosterSchedulePeriodConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ShiftPlanning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="RosterSchedulePeriod"/> to the roster_schedule_periods table.</summary>
public sealed class RosterSchedulePeriodConfiguration : IEntityTypeConfiguration<RosterSchedulePeriod>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RosterSchedulePeriod> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("roster_schedule_periods");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LocationOrDepartmentId);
        _ = builder.Property(e => e.ProductionLineId);
        _ = builder.Property(e => e.PeriodType).HasMaxLength(12);
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2);
        _ = builder.Property(e => e.StartDate);
        _ = builder.Property(e => e.EndDate);
        _ = builder.Property(e => e.Status).HasMaxLength(12);
        _ = builder.Property(e => e.PublishedAt);
        _ = builder.Property(e => e.PublishedBy);
        _ = builder.Property(e => e.LockedAt);
        _ = builder.Property(e => e.LockedBy);
        _ = builder.HasIndex(e => new { e.TenantId, e.StartDate, e.EndDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.LocationOrDepartmentId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductionLineId });
    }
}
