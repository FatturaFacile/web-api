// <copyright file="LedgerVatCodeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="LedgerVatCode"/> to the Laravel table "vat_codes": the code is unique in a tenant and the tax accounts are
/// foreign keys that are cleared when the account is deleted.
/// </summary>
public sealed class LedgerVatCodeConfiguration : IEntityTypeConfiguration<LedgerVatCode>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LedgerVatCode> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("vat_codes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.Code).HasMaxLength(LedgerVatCode.CodeMaxLength).IsRequired();
        _ = builder.Property(c => c.Description).HasMaxLength(LedgerVatCode.DescriptionMaxLength);
        _ = builder.Property(c => c.CountryIso).HasColumnName("country_iso").HasMaxLength(LedgerVatCode.CountryLength).IsRequired();
        _ = builder.Property(c => c.Rate).HasPrecision(5, 2);
        _ = builder.Property(c => c.TaxRatePercent).HasPrecision(5, 2);
        _ = builder.Property(c => c.Nature).HasMaxLength(LedgerVatCode.NatureMaxLength);
        _ = builder.Property(c => c.IsSplitPayment);
        _ = builder.Property(c => c.IsReverseCharge);
        _ = builder.Property(c => c.IsActive);
        _ = builder.Property(c => c.SssRatePercent).HasPrecision(5, 2);
        _ = builder.Property(c => c.EstvBox).HasMaxLength(LedgerVatCode.NatureMaxLength);
        _ = builder.Property(c => c.SalesTaxAccountId).HasColumnName("gl_sales_tax_account_id");
        _ = builder.Property(c => c.PurchaseTaxAccountId).HasColumnName("gl_purchase_tax_account_id");
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(c => c.SalesTaxAccountId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(c => c.PurchaseTaxAccountId).OnDelete(DeleteBehavior.SetNull);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(c => new { c.TenantId, c.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(c => c.CountryIso);
    }
}
