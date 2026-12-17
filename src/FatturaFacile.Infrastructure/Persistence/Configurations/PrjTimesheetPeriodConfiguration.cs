// <copyright file="PrjTimesheetPeriodConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjTimesheetPeriod"/>.</summary>
public sealed class PrjTimesheetPeriodConfiguration : IEntityTypeConfiguration<PrjTimesheetPeriod>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjTimesheetPeriod> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_timesheet_periods");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.EmployeeUserId);
        _ = builder.Property(e => e.WeekIso).HasMaxLength(8).IsRequired();
        _ = builder.Property(e => e.StartDate);
        _ = builder.Property(e => e.EndDate);
        _ = builder.Property(e => e.TotalLoggedHours).HasPrecision(9, 2);
        _ = builder.Property(e => e.BillableHours).HasPrecision(9, 2);
        _ = builder.Property(e => e.NonBillableHours).HasPrecision(9, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.LineManagerId);
        _ = builder.Property(e => e.LineManagerApprovedBy);
        _ = builder.Property(e => e.LineManagerApprovedAt);
        _ = builder.Property(e => e.RejectedBy);
        _ = builder.Property(e => e.RejectedAt);
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(1000);
        _ = builder.Property(e => e.AttendanceHours).HasPrecision(9, 2);
        _ = builder.Property(e => e.AttendanceDeltaHours).HasPrecision(9, 2);
        _ = builder.Property(e => e.AttendanceStatus).HasMaxLength(20);
        _ = builder.Property(e => e.DiscrepancyNote).HasMaxLength(1000);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeUserId, e.WeekIso }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
