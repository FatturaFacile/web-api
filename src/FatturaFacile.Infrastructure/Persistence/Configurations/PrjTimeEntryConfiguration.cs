// <copyright file="PrjTimeEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjTimeEntry"/>.</summary>
public sealed class PrjTimeEntryConfiguration : IEntityTypeConfiguration<PrjTimeEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjTimeEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_timesheets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.TaskId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Role).HasMaxLength(100);
        _ = builder.Property(e => e.WorkDate);
        _ = builder.Property(e => e.HoursWorked).HasPrecision(9, 2);
        _ = builder.Property(e => e.OvertimeHours).HasPrecision(9, 2);
        _ = builder.Property(e => e.IsBillable);
        _ = builder.Property(e => e.CostRate).HasPrecision(18, 2);
        _ = builder.Property(e => e.ChargeRate).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalCharge).HasPrecision(18, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.Property(e => e.RejectedBy);
        _ = builder.Property(e => e.RejectedAt);
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(1000);
        _ = builder.Property(e => e.CostEntryId);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.WorkSummary).HasMaxLength(2000);
        _ = builder.Property(e => e.TimesheetPeriodId);
        _ = builder.Property(e => e.WbsNodeId);
        _ = builder.Property(e => e.ActivityTypeCode).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ApprovalStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PmApprovedBy);
        _ = builder.Property(e => e.PmApprovedAt);
        _ = builder.Property(e => e.PmRejectionReason).HasMaxLength(1000);
        _ = builder.Property(e => e.BillingStatus).HasMaxLength(20).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.WorkDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.TimesheetPeriodId });
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId, e.WorkDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.BillingStatus });
    }
}
