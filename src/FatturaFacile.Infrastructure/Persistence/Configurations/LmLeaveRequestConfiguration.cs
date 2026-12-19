// <copyright file="LmLeaveRequestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LmLeaveRequest"/> to the lm_leave_requests table.</summary>
public sealed class LmLeaveRequestConfiguration : IEntityTypeConfiguration<LmLeaveRequest>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LmLeaveRequest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("lm_leave_requests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.DepartmentId);
        _ = builder.Property(e => e.PolicyId);
        _ = builder.Property(e => e.LedgerId);
        _ = builder.Property(e => e.RequestNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Country).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.LeaveType).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.StartDate);
        _ = builder.Property(e => e.EndDate);
        _ = builder.Property(e => e.HalfDayOrHourlyDuration).HasMaxLength(40);
        _ = builder.Property(e => e.DurationUnit).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.RequestedDays).HasPrecision(6, 2);
        _ = builder.Property(e => e.RequestedHours).HasPrecision(8, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.InpsMedicalCertificateProtocolNumber);
        _ = builder.Property(e => e.SuvaClaimNumber);
        _ = builder.Property(e => e.InailClaimNumber);
        _ = builder.Property(e => e.MedicalCertificateDocId);
        _ = builder.Property(e => e.CertificateIssueDate);
        _ = builder.Property(e => e.IsAccidentOccupational);
        _ = builder.Property(e => e.IsFaultAbsence);
        _ = builder.Property(e => e.IsPregnancyRelated);
        _ = builder.Property(e => e.IjmKtgWaitingDays);
        _ = builder.Property(e => e.IpgEoAllowanceCode).HasMaxLength(40);
        _ = builder.Property(e => e.Legge104BeneficiaryRef);
        _ = builder.Property(e => e.IndemnityBreakdownJson);
        _ = builder.Property(e => e.StaffingCheckResultJson);
        _ = builder.Property(e => e.WorkflowInstanceId);
        _ = builder.Property(e => e.IsLocked);
        _ = builder.Property(e => e.ApprovedByUserId);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.Property(e => e.RejectionReason);
        _ = builder.Property(e => e.Notes);
        _ = builder.Property(e => e.MetadataJson);
        _ = builder.HasIndex(e => new { e.TenantId, e.RequestNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.StartDate, e.EndDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.LeaveType });
    }
}
