// <copyright file="AttTimesheetConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AttTimesheet"/>.</summary>
public sealed class AttTimesheetConfiguration : IEntityTypeConfiguration<AttTimesheet>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AttTimesheet> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("att_timesheets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.WorkDate);
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.SecoRegime).HasMaxLength(30);
        _ = builder.Property(e => e.WorkMode).HasMaxLength(30);
        _ = builder.Property(e => e.FirstClockInAt);
        _ = builder.Property(e => e.LastClockOutAt);
        _ = builder.Property(e => e.ScheduledMinutes);
        _ = builder.Property(e => e.ActualWorkedMinutes);
        _ = builder.Property(e => e.BreakMinutes);
        _ = builder.Property(e => e.MandatoryUnpaidBreakDeductedMinutes);
        _ = builder.Property(e => e.DeltaFlextimeMinutes);
        _ = builder.Property(e => e.SwissUeberstundenMinutes);
        _ = builder.Property(e => e.SwissUeberzeitMinutes);
        _ = builder.Property(e => e.ItalianOvertimeMinutes);
        _ = builder.Property(e => e.ApprovedOvertimeMinutes);
        _ = builder.Property(e => e.OvertimeCompensationMode).HasMaxLength(30);
        _ = builder.Property(e => e.NightShiftMinutes);
        _ = builder.Property(e => e.SundayHolidayMinutes);
        _ = builder.Property(e => e.MealVoucherEligible);
        _ = builder.Property(e => e.ComplianceStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ComplianceAnomalies);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ValidatedAt);
        _ = builder.Property(e => e.ValidatedByUserId);
        _ = builder.Property(e => e.ValidationNote).HasMaxLength(1000);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.Property(e => e.ClosedByUserId);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.WorkDate }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.WorkDate, e.Status });
    }
}
