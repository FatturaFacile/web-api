// <copyright file="VatSettlementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="VatSettlement"/> to the Laravel table "vat_settlements": one settlement per tenant and period; the settlement
/// and payment entries are foreign keys that are cleared when the entry is deleted.
/// </summary>
public sealed class VatSettlementConfiguration : IEntityTypeConfiguration<VatSettlement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<VatSettlement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("vat_settlements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.FiscalPeriodId);
        _ = builder.Property(s => s.PeriodType).HasMaxLength(VatSettlement.CodeMaxLength).IsRequired();
        _ = builder.Property(s => s.Year);
        _ = builder.Property(s => s.Period);
        _ = builder.Property(s => s.SettlementPeriod).HasMaxLength(VatSettlement.CodeMaxLength).IsRequired();
        _ = builder.Property(s => s.PeriodFrom);
        _ = builder.Property(s => s.PeriodTo);
        _ = builder.Property(s => s.Country).HasMaxLength(VatSettlement.CountryLength).IsRequired();
        _ = builder.Property(s => s.Currency).HasMaxLength(VatSettlement.CurrencyLength).IsRequired();
        _ = builder.Property(s => s.Status).HasMaxLength(VatSettlement.CodeMaxLength).IsRequired();
        _ = builder.Property(s => s.Regime).HasMaxLength(VatSettlement.CodeMaxLength).IsRequired();
        _ = builder.Property(s => s.TotalDebitVat).HasPrecision(18, VatSettlement.AmountDecimals);
        _ = builder.Property(s => s.TotalCreditVat).HasPrecision(18, VatSettlement.AmountDecimals);
        _ = builder.Property(s => s.IsPaid);
        _ = builder.Property(s => s.OutputVatAmount).HasPrecision(18, VatSettlement.TaxDecimals);
        _ = builder.Property(s => s.InputVatAmount).HasPrecision(18, VatSettlement.TaxDecimals);
        _ = builder.Property(s => s.PriorCreditUsed).HasPrecision(18, VatSettlement.TaxDecimals);
        _ = builder.Property(s => s.NetVatPayable).HasPrecision(18, VatSettlement.TaxDecimals);
        _ = builder.Property(s => s.NetVatCredit).HasPrecision(18, VatSettlement.TaxDecimals);
        _ = builder.Property(s => s.Turnover).HasPrecision(18, VatSettlement.AmountDecimals);
        _ = builder.Property(s => s.TaxableTurnover).HasPrecision(18, VatSettlement.AmountDecimals);
        _ = builder.Property(s => s.GrossTurnover).HasPrecision(18, VatSettlement.AmountDecimals);
        _ = builder.Property(s => s.ExemptTurnover).HasPrecision(18, VatSettlement.AmountDecimals);
        _ = builder.Property(s => s.PassiveOperations).HasPrecision(18, VatSettlement.AmountDecimals);
        _ = builder.Property(s => s.PreviousDebit).HasPrecision(18, VatSettlement.AmountDecimals);
        _ = builder.Property(s => s.InterestAmount).HasPrecision(18, VatSettlement.AmountDecimals);
        _ = builder.Property(s => s.PayableAmount).HasPrecision(18, VatSettlement.AmountDecimals);
        _ = builder.Property(s => s.BelowMinimumPayment);
        _ = builder.Property(s => s.AcquisitionTaxBase).HasPrecision(18, VatSettlement.AmountDecimals);
        _ = builder.Property(s => s.AcquisitionTaxAmount).HasPrecision(18, VatSettlement.TaxDecimals);
        _ = builder.Property(s => s.GrossInputVatForfeited).HasPrecision(18, VatSettlement.TaxDecimals);
        _ = builder.Property(s => s.FlatRateAdjustmentAmount).HasPrecision(18, VatSettlement.TaxDecimals);
        _ = builder.Property(s => s.RateBreakdownJson).HasColumnName("rate_breakdown").IsRequired();
        _ = builder.Property(s => s.WarningsJson).HasColumnName("warnings").IsRequired();
        _ = builder.Property(s => s.EstvBoxesJson).HasColumnName("estv_boxes").IsRequired();
        _ = builder.Property(s => s.Details);
        _ = builder.Property(s => s.PreviousSettlementId);
        _ = builder.Property(s => s.CalculatedBy);
        _ = builder.Property(s => s.SettlementJournalId);
        _ = builder.Property(s => s.PostedAt);
        _ = builder.Property(s => s.PostedBy);
        _ = builder.Property(s => s.PaidAt);
        _ = builder.Property(s => s.PaidBy);
        _ = builder.Property(s => s.PaymentDate);
        _ = builder.Property(s => s.PaymentJournalId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<FiscalPeriod>().WithMany().HasForeignKey(s => s.FiscalPeriodId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<JournalEntry>().WithMany().HasForeignKey(s => s.SettlementJournalId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<JournalEntry>().WithMany().HasForeignKey(s => s.PaymentJournalId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(s => new { s.TenantId, s.PeriodType, s.Year, s.Period }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(s => s.Year);
    }
}
