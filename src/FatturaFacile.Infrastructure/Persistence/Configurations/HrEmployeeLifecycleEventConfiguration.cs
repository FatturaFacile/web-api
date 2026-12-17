// <copyright file="HrEmployeeLifecycleEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="EmployeeLifecycleEvent"/> to the hr_employee_lifecycle_events table.</summary>
public sealed class HrEmployeeLifecycleEventConfiguration : IEntityTypeConfiguration<EmployeeLifecycleEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EmployeeLifecycleEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_employee_lifecycle_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EventType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.FromStatus).HasMaxLength(40);
        _ = builder.Property(e => e.ToStatus).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Reason).HasMaxLength(1000);
        _ = builder.Property(e => e.FromSalary).HasPrecision(18, 2);
        _ = builder.Property(e => e.ToSalary).HasPrecision(18, 2);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.EffectiveDate);
        _ = builder.Property(e => e.ToDepartmentId);
        _ = builder.Property(e => e.FromDepartmentId);
        _ = builder.Property(e => e.FromPositionId);
        _ = builder.Property(e => e.FromJobGradeId);
        _ = builder.Property(e => e.Snapshot);
        _ = builder.Property(e => e.ToPositionId);
        _ = builder.Property(e => e.ToJobGradeId);
        _ = builder.Property(e => e.InitiatedByUserId);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId });
    }
}
