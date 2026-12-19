// <copyright file="PayrollSalaryCertificateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollSalaryCertificate"/> to the payroll_salary_certificates table.</summary>
public sealed class PayrollSalaryCertificateConfiguration : IEntityTypeConfiguration<PayrollSalaryCertificate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollSalaryCertificate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_salary_certificates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.PeriodFrom);
        _ = builder.Property(e => e.PeriodTo);
        _ = builder.Property(e => e.Box1Salary).HasPrecision(18, 2);
        _ = builder.Property(e => e.Box2Benefits).HasPrecision(18, 2);
        _ = builder.Property(e => e.Box3Irregular).HasPrecision(18, 2);
        _ = builder.Property(e => e.Box4Capital).HasPrecision(18, 2);
        _ = builder.Property(e => e.Box7Other).HasPrecision(18, 2);
        _ = builder.Property(e => e.Box8Gross).HasPrecision(18, 2);
        _ = builder.Property(e => e.Box9SocialContributions).HasPrecision(18, 2);
        _ = builder.Property(e => e.Box10Pension).HasPrecision(18, 2);
        _ = builder.Property(e => e.Box11Net).HasPrecision(18, 2);
        _ = builder.Property(e => e.Box12WithholdingTax).HasPrecision(18, 2);
        _ = builder.Property(e => e.Box13Expenses).HasPrecision(18, 2);
        _ = builder.Property(e => e.Remarks).HasMaxLength(2000);
        _ = builder.Property(e => e.GeneratedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Year, e.EmployeeId });
    }
}
