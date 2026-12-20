// <copyright file="PayrollWithholdingTaxTariffRecordConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollWithholdingTaxTariffRecord"/>.</summary>
public sealed class PayrollWithholdingTaxTariffRecordConfiguration : IEntityTypeConfiguration<PayrollWithholdingTaxTariffRecord>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollWithholdingTaxTariffRecord> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_withholding_tax_tariffs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Canton).HasMaxLength(2);
        _ = builder.Property(e => e.TariffCode).HasMaxLength(10);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.IncomeFrom).HasPrecision(12, 2);
        _ = builder.Property(e => e.IncomeStep).HasPrecision(12, 2);
        _ = builder.Property(e => e.MinimumTax).HasPrecision(12, 2);
        _ = builder.Property(e => e.RatePercent).HasPrecision(7, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.Canton, e.ValidFrom, e.TariffCode });
    }
}
