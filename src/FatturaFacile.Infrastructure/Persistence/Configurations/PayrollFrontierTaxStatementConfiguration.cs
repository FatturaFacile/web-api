// <copyright file="PayrollFrontierTaxStatementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollFrontierTaxStatement"/> to the payroll_frontier_tax_statements table.</summary>
public sealed class PayrollFrontierTaxStatementConfiguration : IEntityTypeConfiguration<PayrollFrontierTaxStatement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollFrontierTaxStatement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_frontier_tax_statements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Regime).HasMaxLength(20);
        _ = builder.Property(e => e.ExchangeRate).HasPrecision(12, 6);
        _ = builder.Property(e => e.GrossEur).HasPrecision(18, 2);
        _ = builder.Property(e => e.TaxableBaseEur).HasPrecision(18, 2);
        _ = builder.Property(e => e.SwissTaxPaidEur).HasPrecision(18, 2);
        _ = builder.Property(e => e.CreditArt165Eur).HasPrecision(18, 2);
        _ = builder.Property(e => e.ResidualIrpefEur).HasPrecision(18, 2);
        _ = builder.Property(e => e.Figures);
        _ = builder.Property(e => e.GeneratedAt);
        _ = builder.Property(e => e.GeneratedBy);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.Year }).IsUnique();
    }
}
