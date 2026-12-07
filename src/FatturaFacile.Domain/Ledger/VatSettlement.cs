// <copyright file="VatSettlement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The VAT settlement of a period (table "vat_settlements", Laravel "VatSettlement"): the output and input VAT, the credit and the
/// debit carried, the interest and the amount to pay. It is calculated, then posted to the ledger, then paid.
/// </summary>
public sealed class VatSettlement : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the period type, the status, the regime and the period label.
    /// </summary>
    public const int CodeMaxLength = 30;

    /// <summary>
    /// The length of an ISO country code.
    /// </summary>
    public const int CountryLength = 2;

    /// <summary>
    /// The length of a currency code.
    /// </summary>
    public const int CurrencyLength = 3;

    /// <summary>
    /// The number of decimals of the VAT amounts.
    /// </summary>
    public const int TaxDecimals = 4;

    /// <summary>
    /// The number of decimals of the turnover and payment amounts.
    /// </summary>
    public const int AmountDecimals = 2;

    /// <summary>
    /// Initializes a new instance of the <see cref="VatSettlement"/> class.
    /// </summary>
    /// <param name="periodType">The periodicity (monthly, quarterly or semiannual).</param>
    /// <param name="year">The year.</param>
    /// <param name="period">The number of the month, quarter or half.</param>
    /// <param name="periodFrom">The first day of the period.</param>
    /// <param name="periodTo">The last day of the period.</param>
    /// <param name="country">The ISO country of the tenant.</param>
    /// <param name="currency">The accounting currency.</param>
    /// <param name="fiscalPeriodId">The fiscal period the settlement was asked for, if any.</param>
    /// <exception cref="ArgumentException">The period type is unknown or the dates are reversed.</exception>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The identity of a settlement: period, dates, country and currency, bound by name by the persistence mapping.")]
    public VatSettlement(string periodType, int year, int period, DateOnly periodFrom, DateOnly periodTo, string country, string currency, Guid? fiscalPeriodId)
    {
        if (!VatPeriodicities.All.Contains(periodType, StringComparer.Ordinal))
        {
            throw new ArgumentException("The period type is not accepted.", nameof(periodType));
        }

        if (periodTo < periodFrom)
        {
            throw new ArgumentException("The period ends before it starts.", nameof(periodTo));
        }

        PeriodType = periodType;
        Year = year;
        Period = period;
        PeriodFrom = periodFrom;
        PeriodTo = periodTo;
        Country = CatalogText.Required(country, CountryLength, nameof(country)).ToUpperInvariant();
        Currency = CatalogText.Required(currency, CurrencyLength, nameof(currency)).ToUpperInvariant();
        FiscalPeriodId = fiscalPeriodId;
        SettlementPeriod = Label(periodType, year, period);
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the fiscal period the settlement was asked for.
    /// </summary>
    public Guid? FiscalPeriodId { get; }

    /// <summary>
    /// Gets the periodicity.
    /// </summary>
    public string PeriodType { get; }

    /// <summary>
    /// Gets the year.
    /// </summary>
    public int Year { get; }

    /// <summary>
    /// Gets the number of the month, quarter or half.
    /// </summary>
    public int Period { get; }

    /// <summary>
    /// Gets the label of the period, such as "2026-03", "2026-Q1" or "2026-H1".
    /// </summary>
    public string SettlementPeriod { get; }

    /// <summary>
    /// Gets the first day of the period.
    /// </summary>
    public DateOnly PeriodFrom { get; }

    /// <summary>
    /// Gets the last day of the period.
    /// </summary>
    public DateOnly PeriodTo { get; }

    /// <summary>
    /// Gets the ISO country of the tenant.
    /// </summary>
    public string Country { get; }

    /// <summary>
    /// Gets the accounting currency.
    /// </summary>
    public string Currency { get; }

    /// <summary>
    /// Gets the status (see <see cref="VatSettlementStatuses"/>).
    /// </summary>
    public string Status { get; private set; } = VatSettlementStatuses.Calculated;

    /// <summary>
    /// Gets the regime the settlement was calculated with.
    /// </summary>
    public string Regime { get; private set; } = VatPeriodicities.RegimeEffective;

    /// <summary>
    /// Gets the output VAT (the VAT on debit), the legacy column "total_debit_vat" of the Laravel table.
    /// </summary>
    public decimal TotalDebitVat { get; private set; }

    /// <summary>
    /// Gets the input VAT (the VAT on credit), the legacy column "total_credit_vat" of the Laravel table.
    /// </summary>
    public decimal TotalCreditVat { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the settlement is paid, the legacy column "is_paid" of the Laravel table.
    /// </summary>
    public bool IsPaid { get; private set; }

    /// <summary>
    /// Gets the output VAT.
    /// </summary>
    public decimal OutputVatAmount { get; private set; }

    /// <summary>
    /// Gets the input VAT.
    /// </summary>
    public decimal InputVatAmount { get; private set; }

    /// <summary>
    /// Gets the credit of the previous settlement that was used.
    /// </summary>
    public decimal PriorCreditUsed { get; private set; }

    /// <summary>
    /// Gets the VAT payable of the period.
    /// </summary>
    public decimal NetVatPayable { get; private set; }

    /// <summary>
    /// Gets the credit carried to the next settlement.
    /// </summary>
    public decimal NetVatCredit { get; private set; }

    /// <summary>
    /// Gets the turnover.
    /// </summary>
    public decimal Turnover { get; private set; }

    /// <summary>
    /// Gets the taxable turnover.
    /// </summary>
    public decimal TaxableTurnover { get; private set; }

    /// <summary>
    /// Gets the turnover including the output VAT.
    /// </summary>
    public decimal GrossTurnover { get; private set; }

    /// <summary>
    /// Gets the exempt turnover.
    /// </summary>
    public decimal ExemptTurnover { get; private set; }

    /// <summary>
    /// Gets the taxable purchases.
    /// </summary>
    public decimal PassiveOperations { get; private set; }

    /// <summary>
    /// Gets the debit of a previous settlement paid now.
    /// </summary>
    public decimal PreviousDebit { get; private set; }

    /// <summary>
    /// Gets the interest.
    /// </summary>
    public decimal InterestAmount { get; private set; }

    /// <summary>
    /// Gets the amount to pay.
    /// </summary>
    public decimal PayableAmount { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the amount is under the minimum payment.
    /// </summary>
    public bool BelowMinimumPayment { get; private set; }

    /// <summary>
    /// Gets the base of the intra-EU acquisitions.
    /// </summary>
    public decimal AcquisitionTaxBase { get; private set; }

    /// <summary>
    /// Gets the tax of the intra-EU acquisitions.
    /// </summary>
    public decimal AcquisitionTaxAmount { get; private set; }

    /// <summary>
    /// Gets the input VAT that is not deductible under a flat regime.
    /// </summary>
    public decimal GrossInputVatForfeited { get; private set; }

    /// <summary>
    /// Gets the flat-rate adjustment.
    /// </summary>
    public decimal FlatRateAdjustmentAmount { get; private set; }

    /// <summary>
    /// Gets the output VAT by rate as a JSON array.
    /// </summary>
    public string RateBreakdownJson { get; private set; } = "[]";

    /// <summary>
    /// Gets the warnings as a JSON array of texts.
    /// </summary>
    public string WarningsJson { get; private set; } = "[]";

    /// <summary>
    /// Gets the Swiss ESTV boxes as a JSON array.
    /// </summary>
    public string EstvBoxesJson { get; private set; } = "[]";

    /// <summary>
    /// Gets the note about how the settlement was calculated.
    /// </summary>
    public string? Details { get; private set; }

    /// <summary>
    /// Gets the previous settlement.
    /// </summary>
    public Guid? PreviousSettlementId { get; private set; }

    /// <summary>
    /// Gets the user who calculated the settlement last.
    /// </summary>
    public Guid? CalculatedBy { get; private set; }

    /// <summary>
    /// Gets the settlement entry of the ledger.
    /// </summary>
    public Guid? SettlementJournalId { get; private set; }

    /// <summary>
    /// Gets the moment the settlement was posted.
    /// </summary>
    public DateTime? PostedAt { get; private set; }

    /// <summary>
    /// Gets the user who posted the settlement.
    /// </summary>
    public Guid? PostedBy { get; private set; }

    /// <summary>
    /// Gets the moment the settlement was paid.
    /// </summary>
    public DateTime? PaidAt { get; private set; }

    /// <summary>
    /// Gets the user who paid the settlement.
    /// </summary>
    public Guid? PaidBy { get; private set; }

    /// <summary>
    /// Gets the day of the payment.
    /// </summary>
    public DateOnly? PaymentDate { get; private set; }

    /// <summary>
    /// Gets the payment entry of the ledger.
    /// </summary>
    public Guid? PaymentJournalId { get; private set; }

    /// <summary>
    /// Builds the label of a period.
    /// </summary>
    /// <param name="periodType">The periodicity.</param>
    /// <param name="year">The year.</param>
    /// <param name="period">The number of the month, quarter or half.</param>
    /// <returns>The label: "2026-03", "2026-Q1" or "2026-H1".</returns>
    public static string Label(string periodType, int year, int period)
    {
        var text = year.ToString("0000", CultureInfo.InvariantCulture);
        return periodType switch
        {
            VatPeriodicities.Quarterly => string.Create(CultureInfo.InvariantCulture, $"{text}-Q{period}"),
            VatPeriodicities.Semiannual => string.Create(CultureInfo.InvariantCulture, $"{text}-H{period}"),
            _ => string.Create(CultureInfo.InvariantCulture, $"{text}-{period:00}"),
        };
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Stores the result of a calculation.
    /// </summary>
    /// <param name="figures">The figures.</param>
    /// <param name="by">The user who calculated.</param>
    /// <exception cref="InvalidOperationException">The settlement is posted already.</exception>
    public void ApplyCalculation(VatSettlementFigures figures, Guid? by)
    {
        ArgumentNullException.ThrowIfNull(figures);
        if (!string.Equals(Status, VatSettlementStatuses.Calculated, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("A posted settlement cannot be calculated again.");
        }

        Regime = figures.Regime;
        OutputVatAmount = figures.OutputVat;
        TotalDebitVat = Math.Round(figures.OutputVat, AmountDecimals, MidpointRounding.AwayFromZero);
        TotalCreditVat = Math.Round(figures.InputVat, AmountDecimals, MidpointRounding.AwayFromZero);
        InputVatAmount = figures.InputVat;
        PriorCreditUsed = figures.PriorCreditUsed;
        NetVatPayable = figures.NetVatPayable;
        NetVatCredit = figures.NetVatCredit;
        Turnover = figures.Turnover;
        TaxableTurnover = figures.TaxableTurnover;
        GrossTurnover = figures.GrossTurnover;
        ExemptTurnover = figures.ExemptTurnover;
        PassiveOperations = figures.PassiveOperations;
        PreviousDebit = figures.PreviousDebit;
        InterestAmount = figures.InterestAmount;
        PayableAmount = figures.PayableAmount;
        BelowMinimumPayment = figures.BelowMinimumPayment;
        AcquisitionTaxBase = figures.AcquisitionTaxBase;
        AcquisitionTaxAmount = figures.AcquisitionTaxAmount;
        GrossInputVatForfeited = figures.GrossInputVatForfeited;
        FlatRateAdjustmentAmount = figures.FlatRateAdjustmentAmount;
        RateBreakdownJson = figures.RateBreakdownJson;
        WarningsJson = figures.WarningsJson;
        EstvBoxesJson = figures.EstvBoxesJson;
        Details = figures.Details;
        PreviousSettlementId = figures.PreviousSettlementId;
        CalculatedBy = by;
    }

    /// <summary>
    /// Marks the settlement as posted.
    /// </summary>
    /// <param name="journalId">The settlement entry.</param>
    /// <param name="at">The moment of the posting.</param>
    /// <param name="by">The user who posted.</param>
    /// <exception cref="InvalidOperationException">The settlement is not in the calculated status.</exception>
    public void MarkPosted(Guid journalId, DateTime at, Guid? by)
    {
        if (!string.Equals(Status, VatSettlementStatuses.Calculated, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Only a calculated settlement can be posted.");
        }

        Status = VatSettlementStatuses.Posted;
        SettlementJournalId = journalId;
        PostedAt = at;
        PostedBy = by;
    }

    /// <summary>
    /// Marks the settlement as paid.
    /// </summary>
    /// <param name="paymentDate">The day of the payment.</param>
    /// <param name="at">The moment of the payment.</param>
    /// <param name="by">The user who paid.</param>
    /// <param name="journalId">The payment entry, when one was posted.</param>
    /// <exception cref="InvalidOperationException">The settlement is not in the posted status.</exception>
    public void MarkPaid(DateOnly paymentDate, DateTime at, Guid? by, Guid? journalId)
    {
        if (!string.Equals(Status, VatSettlementStatuses.Posted, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Only a posted settlement can be paid.");
        }

        Status = VatSettlementStatuses.Paid;
        IsPaid = true;
        PaymentDate = paymentDate;
        PaidAt = at;
        PaidBy = by;
        PaymentJournalId = journalId;
    }
}
