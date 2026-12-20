// <copyright file="ItalianPayrollDistributionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianPayroll;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ItalianPayrollDistribution"/> to the ipp_payslip_distributions table.</summary>
public sealed class ItalianPayrollDistributionConfiguration : IEntityTypeConfiguration<ItalianPayrollDistribution>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ItalianPayrollDistribution> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ipp_payslip_distributions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PayrollPeriodId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.CedolinoPdfDocumentId);
        _ = builder.Property(e => e.CuPdfDocumentId);
        _ = builder.Property(e => e.NetAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ViewedByEmployeeAt);
        _ = builder.Property(e => e.ViewedFromIp).HasMaxLength(64);
        _ = builder.HasIndex(e => new { e.TenantId, e.PayrollPeriodId, e.EmployeeId });
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId });
    }
}
