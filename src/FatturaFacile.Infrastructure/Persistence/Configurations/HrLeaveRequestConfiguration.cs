// <copyright file="HrLeaveRequestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LeaveRequest"/> to the hr_leave_requests table.</summary>
public sealed class HrLeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LeaveRequest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_leave_requests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.LeaveTypeId);
        _ = builder.Property(e => e.RequestNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.StartDate);
        _ = builder.Property(e => e.EndDate);
        _ = builder.Property(e => e.TotalHours).HasPrecision(8, 2);
        _ = builder.Property(e => e.TotalDays).HasPrecision(8, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.Reason);
        _ = builder.Property(e => e.MedicalCertificateRef);
        _ = builder.Property(e => e.IsLocked);
        _ = builder.Property(e => e.ApprovedByUserId);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(1000);
        _ = builder.Property(e => e.CancelledAt);
        _ = builder.Property(e => e.CancelledByUserId);
        _ = builder.Property(e => e.CancellationReason).HasMaxLength(1000);
        _ = builder.HasIndex(e => new { e.TenantId, e.RequestNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.StartDate });
    }
}
