// <copyright file="PayrollWithholdingStatementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollWithholdingStatement"/>.</summary>
public sealed class PayrollWithholdingStatementConfiguration : IEntityTypeConfiguration<PayrollWithholdingStatement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollWithholdingStatement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_withholding_statements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.PeriodType).HasMaxLength(20);
        _ = builder.Property(e => e.Period);
        _ = builder.Property(e => e.Canton).HasMaxLength(2);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.Property(e => e.EmployeeCount);
        _ = builder.Property(e => e.TotalGrossSalary).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalWithholdingTaxBasis).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalWithholdingTax).HasPrecision(18, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.Year, e.PeriodType, e.Period, e.Canton });
    }
}
