// <copyright file="HrLeaveAccrualPolicyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LeaveAccrualPolicy"/> to the hr_leave_accrual_policies table.</summary>
public sealed class HrLeaveAccrualPolicyConfiguration : IEntityTypeConfiguration<LeaveAccrualPolicy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LeaveAccrualPolicy> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_leave_accrual_policies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LeaveTypeId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.EmploymentType).HasMaxLength(40);
        _ = builder.Property(e => e.AnnualEntitlementHours).HasPrecision(8, 2);
        _ = builder.Property(e => e.AccrualFrequency).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ProrateByFte);
        _ = builder.Property(e => e.MaxBalanceHours).HasPrecision(8, 2);
        _ = builder.Property(e => e.MaxCarryoverHours).HasPrecision(8, 2);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.SourceReference).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.LeaveTypeId });
    }
}
