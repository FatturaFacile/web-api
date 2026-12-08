// <copyright file="SwissVatReturn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SwissVat;

/// <summary>
/// The Swiss VAT return of one period (Laravel "SwissVatReturn", table "swiss_vat_returns"): the boxes of the Federal Tax
/// Administration form, the quadratura report and the reconciliation lines. It is calculated (and recalculated) until it is
/// finalized; a finalized return is frozen.
/// </summary>
public sealed class SwissVatReturn : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the period label.
    /// </summary>
    public const int PeriodLabelMaxLength = 30;

    /// <summary>
    /// The maximum length of the reference of the Federal Tax Administration.
    /// </summary>
    public const int ReferenceMaxLength = 100;

    /// <summary>
    /// The currency of a return: the Swiss VAT is always declared in Swiss francs.
    /// </summary>
    public const string ReturnCurrency = "CHF";

    /// <summary>
    /// Initializes a new instance of the <see cref="SwissVatReturn"/> class.
    /// </summary>
    /// <param name="fiscalYear">The fiscal year.</param>
    /// <param name="periodType">The period type ("quarterly", "semiannual" or "monthly").</param>
    /// <param name="periodNumber">The number of the period in the year.</param>
    /// <param name="periodLabel">The label of the period.</param>
    /// <param name="periodFrom">The first day of the period.</param>
    /// <param name="periodTo">The last day of the period.</param>
    /// <exception cref="ArgumentException">A value is not valid.</exception>
    public SwissVatReturn(int fiscalYear, string periodType, int periodNumber, string periodLabel, DateOnly periodFrom, DateOnly periodTo)
    {
        Require(SwissVatVocabulary.IsReportingFrequency(periodType), "The period type is not supported.", nameof(periodType));
        Require(periodNumber >= 1, "The period number must be at least 1.", nameof(periodNumber));
        Require(periodTo >= periodFrom, "The period cannot end before it starts.", nameof(periodTo));
        FiscalYear = fiscalYear;
        PeriodType = periodType;
        PeriodNumber = periodNumber;
        PeriodLabel = CatalogText.Required(periodLabel, PeriodLabelMaxLength, nameof(periodLabel));
        PeriodFrom = periodFrom;
        PeriodTo = periodTo;
    }

    private SwissVatReturn()
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the fiscal year.
    /// </summary>
    public int FiscalYear { get; }

    /// <summary>
    /// Gets the period type.
    /// </summary>
    public string PeriodType { get; } = SwissVatVocabulary.FrequencyQuarterly;

    /// <summary>
    /// Gets the number of the period in the year.
    /// </summary>
    public int PeriodNumber { get; }

    /// <summary>
    /// Gets the label of the period.
    /// </summary>
    public string PeriodLabel { get; } = string.Empty;

    /// <summary>
    /// Gets the first day of the period.
    /// </summary>
    public DateOnly PeriodFrom { get; }

    /// <summary>
    /// Gets the last day of the period.
    /// </summary>
    public DateOnly PeriodTo { get; }

    /// <summary>
    /// Gets the accounting method the return was calculated with.
    /// </summary>
    public string AccountingMethod { get; private set; } = SwissVatVocabulary.AccountingEffective;

    /// <summary>
    /// Gets the consideration basis the return was calculated with.
    /// </summary>
    public string ConsiderationBasis { get; private set; } = SwissVatVocabulary.ConsiderationAgreed;

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; private set; } = ReturnCurrency;

    /// <summary>
    /// Gets the status ("draft", "calculated", "validated", "finalized" or "submitted").
    /// </summary>
    public string Status { get; private set; } = SwissVatVocabulary.ReturnDraft;

    /// <summary>
    /// Gets the total consideration (box 200).
    /// </summary>
    public decimal Box200TotalTurnover { get; private set; }

    /// <summary>
    /// Gets the total deductions (box 289).
    /// </summary>
    public decimal Box289TotalDeductions { get; private set; }

    /// <summary>
    /// Gets the taxable turnover (box 299).
    /// </summary>
    public decimal Box299TaxableTurnover { get; private set; }

    /// <summary>
    /// Gets the total tax due (box 399).
    /// </summary>
    public decimal Box399TotalOutputTax { get; private set; }

    /// <summary>
    /// Gets the total input tax deduction (box 479).
    /// </summary>
    public decimal Box479TotalInputTax { get; private set; }

    /// <summary>
    /// Gets the amount payable (box 500).
    /// </summary>
    public decimal Box500PayableAmount { get; private set; }

    /// <summary>
    /// Gets the credit in favour of the taxable person (box 510).
    /// </summary>
    public decimal Box510CreditAmount { get; private set; }

    /// <summary>
    /// Gets the gross turnover.
    /// </summary>
    public decimal GrossTurnover { get; private set; }

    /// <summary>
    /// Gets the VAT that was invoiced.
    /// </summary>
    public decimal InvoicedVatTotal { get; private set; }

    /// <summary>
    /// Gets the input VAT that is forfeited by the flat rate method.
    /// </summary>
    public decimal ForfeitedInputVat { get; private set; }

    /// <summary>
    /// Gets the flat rate revenue adjustment.
    /// </summary>
    public decimal SssRevenueAdjustment { get; private set; }

    /// <summary>
    /// Gets the base of the reverse-charge services.
    /// </summary>
    public decimal BezugsteuerBase { get; private set; }

    /// <summary>
    /// Gets the tax of the reverse-charge services.
    /// </summary>
    public decimal BezugsteuerTax { get; private set; }

    /// <summary>
    /// Gets the adjustments reported in box 410.
    /// </summary>
    public decimal AdjustmentsBox410 { get; private set; }

    /// <summary>
    /// Gets the adjustments reported in box 415.
    /// </summary>
    public decimal AdjustmentsBox415 { get; private set; }

    /// <summary>
    /// Gets the adjustments reported in box 420.
    /// </summary>
    public decimal AdjustmentsBox420 { get; private set; }

    /// <summary>
    /// Gets the JSON document of the form and its boxes.
    /// </summary>
    public string AfcBoxesJson { get; private set; } = "{}";

    /// <summary>
    /// Gets a value indicating whether every blocking quadratura check passed.
    /// </summary>
    public bool QuadraturaPassed { get; private set; }

    /// <summary>
    /// Gets the JSON document of the quadratura report.
    /// </summary>
    public string? QuadraturaReportJson { get; private set; }

    /// <summary>
    /// Gets the JSON array of the reconciliation lines.
    /// </summary>
    public string? ReconciliationLinesJson { get; private set; }

    /// <summary>
    /// Gets the instant the return was finalized.
    /// </summary>
    public DateTime? FinalizedAt { get; private set; }

    /// <summary>
    /// Gets the user that finalized the return.
    /// </summary>
    public Guid? FinalizedBy { get; private set; }

    /// <summary>
    /// Gets the instant the return was submitted.
    /// </summary>
    public DateTime? SubmittedAt { get; }

    /// <summary>
    /// Gets the reference the Federal Tax Administration gave to the submission.
    /// </summary>
    public string? SuissetaxReference { get; }

    /// <summary>
    /// Gets a value indicating whether the return is frozen (finalized or submitted).
    /// </summary>
    public bool IsLocked => string.Equals(Status, SwissVatVocabulary.ReturnFinalized, StringComparison.Ordinal)
        || string.Equals(Status, SwissVatVocabulary.ReturnSubmitted, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Stores the result of a calculation: the return is "calculated" afterwards.
    /// </summary>
    /// <param name="figures">The figures.</param>
    /// <exception cref="InvalidOperationException">The return is finalized.</exception>
    public void ApplyCalculation(SwissVatReturnFigures figures)
    {
        ArgumentNullException.ThrowIfNull(figures);
        if (IsLocked)
        {
            throw new InvalidOperationException("A finalized return cannot be calculated again.");
        }

        AccountingMethod = figures.AccountingMethod;
        ConsiderationBasis = figures.ConsiderationBasis;
        Box200TotalTurnover = figures.Box200TotalTurnover;
        Box289TotalDeductions = figures.Box289TotalDeductions;
        Box299TaxableTurnover = figures.Box299TaxableTurnover;
        Box399TotalOutputTax = figures.Box399TotalOutputTax;
        Box479TotalInputTax = figures.Box479TotalInputTax;
        Box500PayableAmount = figures.Box500PayableAmount;
        Box510CreditAmount = figures.Box510CreditAmount;
        GrossTurnover = figures.GrossTurnover;
        InvoicedVatTotal = figures.InvoicedVatTotal;
        ForfeitedInputVat = figures.ForfeitedInputVat;
        SssRevenueAdjustment = figures.SssRevenueAdjustment;
        BezugsteuerBase = figures.BezugsteuerBase;
        BezugsteuerTax = figures.BezugsteuerTax;
        AdjustmentsBox410 = figures.AdjustmentsBox410;
        AdjustmentsBox415 = figures.AdjustmentsBox415;
        AdjustmentsBox420 = figures.AdjustmentsBox420;
        AfcBoxesJson = figures.AfcBoxesJson;
        QuadraturaPassed = figures.QuadraturaPassed;
        QuadraturaReportJson = figures.QuadraturaReportJson;
        ReconciliationLinesJson = figures.ReconciliationLinesJson;
        Currency = figures.Currency;
        Status = figures.QuadraturaPassed ? SwissVatVocabulary.ReturnValidated : SwissVatVocabulary.ReturnCalculated;
    }

    /// <summary>
    /// Records that the XML of the return passed the validation.
    /// </summary>
    /// <exception cref="InvalidOperationException">The return is not calculated.</exception>
    public void MarkValidated()
    {
        if (string.Equals(Status, SwissVatVocabulary.ReturnValidated, StringComparison.Ordinal))
        {
            return;
        }

        if (!string.Equals(Status, SwissVatVocabulary.ReturnCalculated, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Only a calculated return can be validated.");
        }

        Status = SwissVatVocabulary.ReturnValidated;
    }

    /// <summary>
    /// Freezes the return.
    /// </summary>
    /// <param name="by">The user that finalizes the return, or <see langword="null"/> when unknown.</param>
    /// <param name="at">The instant.</param>
    /// <exception cref="InvalidOperationException">The return was not calculated, is finalized already or its quadratura failed.</exception>
    public void Finalize(Guid? by, DateTime at)
    {
        if (IsLocked)
        {
            throw new InvalidOperationException("The return is finalized already.");
        }

        if (string.Equals(Status, SwissVatVocabulary.ReturnDraft, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("A return must be calculated before it is finalized.");
        }

        if (!QuadraturaPassed)
        {
            throw new InvalidOperationException("A return whose quadratura failed cannot be finalized.");
        }

        Status = SwissVatVocabulary.ReturnFinalized;
        FinalizedAt = at;
        FinalizedBy = by;
    }

    private static void Require(bool valid, string message, string parameterName)
    {
        if (!valid)
        {
            throw new ArgumentException(message, parameterName);
        }
    }
}
