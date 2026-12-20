// <copyright file="ItalianPayrollAccountingImportConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianPayroll;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ItalianPayrollAccountingImport"/> to the ipp_accounting_imports table.</summary>
public sealed class ItalianPayrollAccountingImportConfiguration : IEntityTypeConfiguration<ItalianPayrollAccountingImport>
{
    private const int Precision = 18;
    private const int Scale = 2;

    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ItalianPayrollAccountingImport> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ipp_accounting_imports");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PayrollPeriodId);
        _ = builder.Property(e => e.TotalGrossWages).HasPrecision(Precision, Scale);
        _ = builder.Property(e => e.InpsEmployeeWithholding).HasPrecision(Precision, Scale);
        _ = builder.Property(e => e.InpsEmployerContribution).HasPrecision(Precision, Scale);
        _ = builder.Property(e => e.IrpefWithholding).HasPrecision(Precision, Scale);
        _ = builder.Property(e => e.RegionalMunicipalAddizionali).HasPrecision(Precision, Scale);
        _ = builder.Property(e => e.TfrMonthlyAccrual).HasPrecision(Precision, Scale);
        _ = builder.Property(e => e.TfrFondoTesoreriaOrPrevidenza).HasPrecision(Precision, Scale);
        _ = builder.Property(e => e.InailAccrual).HasPrecision(Precision, Scale);
        _ = builder.Property(e => e.NetPayable).HasPrecision(Precision, Scale);
        _ = builder.Property(e => e.GlJournalEntryId);
        _ = builder.HasIndex(e => new { e.TenantId, e.PayrollPeriodId });
    }
}
