// <copyright file="ItalianVatAnnualReconciliationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ItalianVatAnnualReconciliation"/> to the Laravel table "it_annual_vat_reconciliations".
/// </summary>
public sealed class ItalianVatAnnualReconciliationConfiguration : IEntityTypeConfiguration<ItalianVatAnnualReconciliation>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ItalianVatAnnualReconciliation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("it_annual_vat_reconciliations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Status).HasMaxLength(ItalianVatAnnualReconciliation.StatusMaxLength).IsRequired();
        _ = builder.Property(e => e.PeriodsJson).HasColumnName("periods").IsRequired();
        _ = builder.Property(e => e.TotalOutputVat).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalInputVat).HasPrecision(15, 2);
        _ = builder.Property(e => e.ProRataPercentage);
        _ = builder.Property(e => e.ProRataAdjustment).HasPrecision(15, 2);
        _ = builder.Property(e => e.PriorYearCredit).HasPrecision(15, 2);
        _ = builder.Property(e => e.InterestTotal).HasPrecision(15, 2);
        _ = builder.Property(e => e.PaidTotal).HasPrecision(15, 2);
        _ = builder.Property(e => e.AnnualDebit).HasPrecision(15, 2);
        _ = builder.Property(e => e.AnnualCredit).HasPrecision(15, 2);
        _ = builder.Property(e => e.LedgerBalance).HasPrecision(15, 2);
        _ = builder.Property(e => e.Difference).HasPrecision(15, 2);
        _ = builder.Property(e => e.IsReconciled);
        _ = builder.Property(e => e.DiagnosticsJson).HasColumnName("diagnostics").IsRequired();
        _ = builder.Property(e => e.FinalizedAt);
        _ = builder.Property(e => e.FinalizedBy);
        _ = builder.Ignore(e => e.IsFinalized);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Year }).IsUnique();
    }
}
