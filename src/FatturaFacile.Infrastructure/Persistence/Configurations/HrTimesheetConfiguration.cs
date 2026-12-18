// <copyright file="HrTimesheetConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="Timesheet"/>.</summary>
public sealed class HrTimesheetConfiguration : IEntityTypeConfiguration<Timesheet>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Timesheet> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_timesheets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.TaskId);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.TimesheetNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.WorkDate);
        _ = builder.Property(e => e.RegularHours).HasPrecision(6, 2);
        _ = builder.Property(e => e.OvertimeHours).HasPrecision(6, 2);
        _ = builder.Property(e => e.TotalHours).HasPrecision(6, 2);
        _ = builder.Property(e => e.BillableHours).HasPrecision(6, 2);
        _ = builder.Property(e => e.HourlyCostRate).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalLaborCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.WorkflowInstanceId);
        _ = builder.Property(e => e.IsLocked);
        _ = builder.Property(e => e.ApprovedByUserId);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.Property(e => e.Description).HasMaxLength(1000);
        _ = builder.HasIndex(e => new { e.TenantId, e.TimesheetNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.WorkDate });
    }
}
