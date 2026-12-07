// <copyright file="SwissVatBezugsteuerEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SwissVat;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SwissVatBezugsteuerEntry"/> to the Laravel table "swiss_vat_bezugsteuer_entries": the reverse-charge services
/// bought from foreign suppliers.
/// </summary>
public sealed class SwissVatBezugsteuerEntryConfiguration : IEntityTypeConfiguration<SwissVatBezugsteuerEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SwissVatBezugsteuerEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("swiss_vat_bezugsteuer_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SwissVatReturnId);
        _ = builder.Property(e => e.SourceDocumentType).HasMaxLength(60);
        _ = builder.Property(e => e.SourceDocumentId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.SupplierName).HasMaxLength(SwissVatBezugsteuerEntry.SupplierNameMaxLength).IsRequired();
        _ = builder.Property(e => e.SupplierCountry).HasMaxLength(SwissVatBezugsteuerEntry.CountryLength).IsRequired();
        _ = builder.Property(e => e.SupplierVatNumber).HasMaxLength(SwissVatBezugsteuerEntry.VatNumberMaxLength);
        _ = builder.Property(e => e.InvoiceNumber).HasMaxLength(SwissVatBezugsteuerEntry.InvoiceNumberMaxLength);
        _ = builder.Property(e => e.InvoiceDate);
        _ = builder.Property(e => e.ServiceCategory).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(SwissVatBezugsteuerEntry.TextMaxLength).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(SwissVatBezugsteuerEntry.CurrencyLength).IsRequired();
        _ = builder.Property(e => e.OriginalNetAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ExchangeRate).HasPrecision(18, 6);
        _ = builder.Property(e => e.NetAmountChf).HasPrecision(18, 2);
        _ = builder.Property(e => e.VatRatePercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.TaxAmountChf).HasPrecision(18, 2);
        _ = builder.Property(e => e.DeductibleInputTaxChf).HasPrecision(18, 2);
        _ = builder.Property(e => e.AfcBox).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.DetectionSource).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DetectionReason).HasMaxLength(SwissVatBezugsteuerEntry.TextMaxLength);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ConfirmedBy);
        _ = builder.Property(e => e.ConfirmedAt);
        _ = builder.Ignore(e => e.IsDeclared);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SwissVatReturn>().WithMany().HasForeignKey(e => e.SwissVatReturnId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.InvoiceDate, e.Status });
    }
}
