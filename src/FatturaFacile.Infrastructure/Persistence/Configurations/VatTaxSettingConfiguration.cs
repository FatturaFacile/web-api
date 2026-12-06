// <copyright file="VatTaxSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="VatTaxSetting"/> to "vat_tax_settings": one row per tenant; the output and input VAT account lists are kept as
/// JSON text and the single accounts are foreign keys that are cleared when the account is deleted.
/// </summary>
public sealed class VatTaxSettingConfiguration : IEntityTypeConfiguration<VatTaxSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<VatTaxSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("vat_tax_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.Periodicity).HasMaxLength(VatTaxSetting.CodeMaxLength);
        _ = builder.Property(s => s.Regime).HasMaxLength(VatTaxSetting.CodeMaxLength).IsRequired();
        _ = builder.Property(s => s.SssRate1).HasPrecision(5, 2);
        _ = builder.Property(s => s.SssRate2).HasPrecision(5, 2);
        _ = builder.Property(s => s.FlatTaxRatesJson).HasColumnName("flat_tax_rates");
        _ = builder.Property(s => s.FlatRateAdjustmentAccountId);
        _ = builder.Property(s => s.AcquisitionTaxAccountId);
        _ = builder.Ignore(s => s.OutputVatAccountIds);
        _ = builder.Property<List<string>>("_outputVatAccountIds")
            .HasColumnName("output_vat_account_ids")
            .HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.Ignore(s => s.InputVatAccountIds);
        _ = builder.Property<List<string>>("_inputVatAccountIds")
            .HasColumnName("input_vat_account_ids")
            .HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.Property(s => s.SettlementAccountId);
        _ = builder.Property(s => s.InterestExpenseAccountId);
        _ = builder.Property(s => s.DeclarantTaxCode).HasMaxLength(VatTaxSetting.DeclarantTaxCodeMaxLength);
        _ = builder.Property(s => s.DeclarantRoleCode).HasMaxLength(VatTaxSetting.DeclarantRoleCodeMaxLength);
        _ = builder.Property(s => s.CarryOverBelowMinimum);
        _ = builder.Property(s => s.MwstBasis).HasMaxLength(VatTaxSetting.CodeMaxLength).IsRequired();
        _ = builder.Property(s => s.LipeProrataPercent).HasPrecision(5, 2);
        _ = builder.Property(s => s.LipeAdvanceAmount).HasPrecision(18, 2);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(s => s.FlatRateAdjustmentAccountId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(s => s.AcquisitionTaxAccountId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(s => s.SettlementAccountId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(s => s.InterestExpenseAccountId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(s => s.TenantId).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
