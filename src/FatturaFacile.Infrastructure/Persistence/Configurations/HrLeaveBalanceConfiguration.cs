// <copyright file="HrLeaveBalanceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LeaveBalance"/> to the hr_leave_balances table.</summary>
public sealed class HrLeaveBalanceConfiguration : IEntityTypeConfiguration<LeaveBalance>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LeaveBalance> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_leave_balances");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.LeaveTypeId);
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.EntitlementHours).HasPrecision(8, 2);
        _ = builder.Property(e => e.CarryoverHours).HasPrecision(8, 2);
        _ = builder.Property(e => e.AccruedHours).HasPrecision(8, 2);
        _ = builder.Property(e => e.UsedHours).HasPrecision(8, 2);
        _ = builder.Property(e => e.PendingHours).HasPrecision(8, 2);
        _ = builder.Property(e => e.AvailableHours).HasPrecision(8, 2);
        _ = builder.Property(e => e.LastAccruedAt);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.LeaveTypeId, e.FiscalYear }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
