// <copyright file="VatSettlementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// A VAT settlement as the API returns it (Laravel "VatSettlementResource"): the VAT amounts are numbers, the turnover and payment
/// amounts are fixed-decimal texts.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="FiscalPeriodId">The fiscal period the settlement was asked for.</param>
/// <param name="SettlementPeriod">The label of the period.</param>
/// <param name="OutputVatAmount">The output VAT.</param>
/// <param name="InputVatAmount">The input VAT.</param>
/// <param name="NetVatPayable">The VAT payable of the period.</param>
/// <param name="NetVatCredit">The credit carried over.</param>
/// <param name="Status">The status.</param>
/// <param name="SettlementJournalId">The settlement entry.</param>
/// <param name="PeriodType">The periodicity.</param>
/// <param name="Year">The year.</param>
/// <param name="Period">The number of the month, quarter or half.</param>
/// <param name="PeriodFrom">The first day.</param>
/// <param name="PeriodTo">The last day.</param>
/// <param name="Country">The country.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Regime">The regime.</param>
/// <param name="Turnover">The turnover.</param>
/// <param name="TaxableTurnover">The taxable turnover.</param>
/// <param name="GrossTurnover">The turnover including the output VAT.</param>
/// <param name="ExemptTurnover">The exempt turnover.</param>
/// <param name="AcquisitionTaxBase">The base of the acquisitions.</param>
/// <param name="AcquisitionTaxAmount">The tax of the acquisitions.</param>
/// <param name="GrossInputVatForfeited">The input VAT that is not deductible.</param>
/// <param name="FlatRateAdjustmentAmount">The flat-rate adjustment.</param>
/// <param name="PassiveOperations">The taxable purchases.</param>
/// <param name="PreviousCredit">The credit of the previous settlement that was used.</param>
/// <param name="PreviousDebit">The debit of the previous settlement that is paid now.</param>
/// <param name="InterestAmount">The interest.</param>
/// <param name="PayableAmount">The amount to pay.</param>
/// <param name="BelowMinimumPayment">Whether the amount is under the minimum payment.</param>
/// <param name="RateBreakdown">The output VAT by rate.</param>
/// <param name="EstvBoxes">The Swiss ESTV boxes.</param>
/// <param name="Warnings">The warnings.</param>
/// <param name="Details">The note about the calculation.</param>
/// <param name="PostedAt">The moment of the posting.</param>
/// <param name="PaidAt">The moment of the payment.</param>
/// <param name="PaymentDate">The day of the payment.</param>
/// <param name="PaymentJournalId">The payment entry.</param>
public sealed record VatSettlementDto(
    Guid Id,
    Guid? TenantId,
    Guid? FiscalPeriodId,
    string SettlementPeriod,
    decimal OutputVatAmount,
    decimal InputVatAmount,
    decimal NetVatPayable,
    decimal NetVatCredit,
    string Status,
    Guid? SettlementJournalId,
    string PeriodType,
    int Year,
    int Period,
    string PeriodFrom,
    string PeriodTo,
    string Country,
    string Currency,
    string Regime,
    string Turnover,
    string TaxableTurnover,
    string GrossTurnover,
    string ExemptTurnover,
    string AcquisitionTaxBase,
    string AcquisitionTaxAmount,
    string GrossInputVatForfeited,
    string FlatRateAdjustmentAmount,
    string PassiveOperations,
    string PreviousCredit,
    string PreviousDebit,
    string InterestAmount,
    string PayableAmount,
    bool BelowMinimumPayment,
    JsonElement RateBreakdown,
    JsonElement EstvBoxes,
    JsonElement Warnings,
    string? Details,
    string? PostedAt,
    string? PaidAt,
    string? PaymentDate,
    Guid? PaymentJournalId)
{
    /// <summary>
    /// Builds the DTO of a settlement.
    /// </summary>
    /// <param name="settlement">The settlement.</param>
    /// <returns>The DTO.</returns>
    public static VatSettlementDto From(VatSettlement settlement)
    {
        ArgumentNullException.ThrowIfNull(settlement);
        return new VatSettlementDto(
            settlement.Id,
            settlement.TenantId,
            settlement.FiscalPeriodId,
            settlement.SettlementPeriod,
            settlement.OutputVatAmount,
            settlement.InputVatAmount,
            settlement.NetVatPayable,
            settlement.NetVatCredit,
            settlement.Status,
            settlement.SettlementJournalId,
            settlement.PeriodType,
            settlement.Year,
            settlement.Period,
            LedgerDateFormat.Day(settlement.PeriodFrom),
            LedgerDateFormat.Day(settlement.PeriodTo),
            settlement.Country,
            settlement.Currency,
            settlement.Regime,
            Two(settlement.Turnover),
            Two(settlement.TaxableTurnover),
            Two(settlement.GrossTurnover),
            Two(settlement.ExemptTurnover),
            Two(settlement.AcquisitionTaxBase),
            Four(settlement.AcquisitionTaxAmount),
            Four(settlement.GrossInputVatForfeited),
            Four(settlement.FlatRateAdjustmentAmount),
            Two(settlement.PassiveOperations),
            Two(settlement.PriorCreditUsed),
            Two(settlement.PreviousDebit),
            Two(settlement.InterestAmount),
            Two(settlement.PayableAmount),
            settlement.BelowMinimumPayment,
            Parse(settlement.RateBreakdownJson),
            Parse(settlement.EstvBoxesJson),
            Parse(settlement.WarningsJson),
            settlement.Details,
            LedgerDateFormat.Instant(settlement.PostedAt),
            LedgerDateFormat.Instant(settlement.PaidAt),
            settlement.PaymentDate is { } day ? LedgerDateFormat.Day(day) : null,
            settlement.PaymentJournalId);
    }

    /// <summary>
    /// Formats an amount with two decimals.
    /// </summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text, such as "12.50".</returns>
    public static string Two(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    /// <summary>
    /// Formats an amount with four decimals.
    /// </summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text, such as "12.5000".</returns>
    public static string Four(decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);

    private static JsonElement Parse(string json)
    {
        using var document = JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "[]" : json);
        return document.RootElement.Clone();
    }
}
