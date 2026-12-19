// <copyright file="LmAccrualLedgerConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LmAccrualLedger"/> to the lm_employee_leave_accrual_ledgers table.</summary>
public sealed class LmAccrualLedgerConfiguration : IEntityTypeConfiguration<LmAccrualLedger>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LmAccrualLedger> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("lm_employee_leave_accrual_ledgers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.PolicyId);
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.Country).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.LeaveType).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.UnitMode).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.PriorYearCarryOver).HasPrecision(8, 2);
        _ = builder.Property(e => e.AccruedYtd).HasPrecision(8, 2);
        _ = builder.Property(e => e.CurtailmentReductionYtd).HasPrecision(8, 2);
        _ = builder.Property(e => e.TakenYtd).HasPrecision(8, 2);
        _ = builder.Property(e => e.PlannedApprovedFuture).HasPrecision(8, 2);
        _ = builder.Property(e => e.PendingApprovalAmount).HasPrecision(8, 2);
        _ = builder.Property(e => e.ProjectedYearEndBalance).HasPrecision(8, 2);
        _ = builder.Property(e => e.AnnualEntitlementTarget).HasPrecision(8, 2);
        _ = builder.Property(e => e.ExpirationDeadlineDate);
        _ = builder.Property(e => e.ExpiringCarryOverAmount).HasPrecision(8, 2);
        _ = builder.Property(e => e.DeadlineAlertLevel).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.LastAccruedPeriod).HasMaxLength(7);
        _ = builder.Property(e => e.AccrualJournalJson);
        _ = builder.Property(e => e.MetadataJson);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.FiscalYear, e.LeaveType }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalYear, e.LeaveType });
    }
}
