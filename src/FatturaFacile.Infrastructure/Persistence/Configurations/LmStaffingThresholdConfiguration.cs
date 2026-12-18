// <copyright file="LmStaffingThresholdConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LmStaffingThreshold"/> to the lm_department_staffing_thresholds table.</summary>
public sealed class LmStaffingThresholdConfiguration : IEntityTypeConfiguration<LmStaffingThreshold>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LmStaffingThreshold> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("lm_department_staffing_thresholds");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DepartmentId);
        _ = builder.Property(e => e.MinPresentCount);
        _ = builder.Property(e => e.MinPresentPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.EnforceHardBlock);
        _ = builder.Property(e => e.EffectiveFrom);
        _ = builder.Property(e => e.EffectiveTo);
        _ = builder.Property(e => e.Notes).HasMaxLength(500);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.DepartmentId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
