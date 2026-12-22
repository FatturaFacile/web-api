// <copyright file="SelfInvoiceLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SelfInvoiceLine"/> to the self_invoice_lines table.</summary>
public sealed class SelfInvoiceLineConfiguration : IEntityTypeConfiguration<SelfInvoiceLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SelfInvoiceLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("self_invoice_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SelfInvoiceId);
        _ = builder.Property(e => e.PassiveInvoiceLineId);
        _ = builder.Property(e => e.LineNumber);
        _ = builder.Property(e => e.Description).HasMaxLength(1000).IsRequired();
        _ = builder.Property(e => e.TransactionNature).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.UnitPriceOriginal).HasPrecision(18, 4);
        _ = builder.Property(e => e.UnitPriceEur).HasPrecision(18, 4);
        _ = builder.Property(e => e.TaxableAmountOriginal).HasPrecision(18, 2);
        _ = builder.Property(e => e.TaxableAmountEur).HasPrecision(18, 2);
        _ = builder.Property(e => e.SourceVatNature).HasMaxLength(10);
        _ = builder.Property(e => e.VatRate).HasPrecision(7, 2);
        _ = builder.Property(e => e.VatNature).HasMaxLength(10);
        _ = builder.Property(e => e.VatAmountEur).HasPrecision(18, 2);
        _ = builder.Property(e => e.DeductibilityPercent).HasPrecision(7, 2);
        _ = builder.Property(e => e.DeductibleVatEur).HasPrecision(18, 2);
        _ = builder.Property(e => e.NonDeductibleVatEur).HasPrecision(18, 2);
        _ = builder.Property(e => e.CostAccountId);
        _ = builder.Property(e => e.NormativeReference).HasMaxLength(190);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SelfInvoice>().WithMany().HasForeignKey(e => e.SelfInvoiceId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.SelfInvoiceId);
    }
}
