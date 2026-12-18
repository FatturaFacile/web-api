// <copyright file="HrPayrollReconciliationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollReconciliation"/> to the hr_payroll_reconciliations table.</summary>
public sealed class HrPayrollReconciliationConfiguration : IEntityTypeConfiguration<PayrollReconciliation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollReconciliation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_payroll_reconciliations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Month);
        _ = builder.Property(e => e.TimePeriodClosingId);
        _ = builder.Property(e => e.Status).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.BlockingCount);
        _ = builder.Property(e => e.WarningCount);
        _ = builder.Property(e => e.OverrideReason);
        _ = builder.Property(e => e.LockedAt);
        _ = builder.Property(e => e.LockedBy);
        _ = builder.Property(e => e.Totals);
        _ = builder.Property(e => e.Employees);
        _ = builder.Property(e => e.Anomalies);
        _ = builder.HasIndex(e => new { e.TenantId, e.Year, e.Month, e.Status }).HasDatabaseName("hr_payroll_recon_period_idx");
        _ = builder.HasIndex(e => new { e.TenantId, e.TimePeriodClosingId }).HasDatabaseName("hr_payroll_recon_closing_idx");
    }
}
