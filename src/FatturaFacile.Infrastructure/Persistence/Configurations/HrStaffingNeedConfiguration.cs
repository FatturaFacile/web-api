// <copyright file="HrStaffingNeedConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="StaffingNeed"/> to the hr_staffing_needs table.</summary>
public sealed class HrStaffingNeedConfiguration : IEntityTypeConfiguration<StaffingNeed>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StaffingNeed> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_staffing_needs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DepartmentId);
        _ = builder.Property(e => e.ShiftTypeId);
        _ = builder.Property(e => e.DayKind).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.RequiredCount);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.HasIndex(e => new { e.TenantId, e.DepartmentId, e.DayKind });
    }
}
