// <copyright file="PayrollPayslipConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollPayslip"/> to the payroll_payslips table.</summary>
public sealed class PayrollPayslipConfiguration : IEntityTypeConfiguration<PayrollPayslip>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollPayslip> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_payslips");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PayrollRunId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Month);
        _ = builder.Property(e => e.GrossSalary).HasPrecision(18, 2);
        _ = builder.Property(e => e.WithholdingTaxBasis).HasPrecision(18, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.PayrollRunId, e.EmployeeId });
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.Year });
    }
}
