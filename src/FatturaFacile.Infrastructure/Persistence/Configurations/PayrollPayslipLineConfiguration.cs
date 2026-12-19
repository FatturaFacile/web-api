// <copyright file="PayrollPayslipLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollPayslipLine"/> to the payroll_payslip_lines table.</summary>
public sealed class PayrollPayslipLineConfiguration : IEntityTypeConfiguration<PayrollPayslipLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollPayslipLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_payslip_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PayslipId);
        _ = builder.Property(e => e.WageTypeCode).HasMaxLength(30);
        _ = builder.Property(e => e.Description).HasMaxLength(255);
        _ = builder.Property(e => e.Amount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Kind).HasMaxLength(20);
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.Rate).HasPrecision(18, 4);
        _ = builder.Property(e => e.CertificateBox).HasMaxLength(10);
        _ = builder.Property(e => e.SortOrder);
        _ = builder.HasIndex(e => new { e.TenantId, e.PayslipId });
    }
}
