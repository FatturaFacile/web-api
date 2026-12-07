// <copyright file="SwissVatDeclarationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;
using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// A Swiss VAT return as the API shows it (Laravel "SwissVatReturnResource"): the boxes of the form are decimal strings, the
/// boxes, the quadratura report and the reconciliation lines are JSON documents.
/// </summary>
/// <param name="Id">The return.</param>
/// <param name="FiscalYear">The fiscal year.</param>
/// <param name="PeriodType">The period type.</param>
/// <param name="PeriodNumber">The number of the period.</param>
/// <param name="PeriodLabel">The label of the period.</param>
/// <param name="PeriodFrom">The first day of the period (yyyy-MM-dd).</param>
/// <param name="PeriodTo">The last day of the period (yyyy-MM-dd).</param>
/// <param name="AccountingMethod">The accounting method.</param>
/// <param name="ConsiderationBasis">The consideration basis.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Status">The status.</param>
/// <param name="DeclarationForm">The form the return is declared on.</param>
/// <param name="Box200TotalTurnover">The total consideration (box 200).</param>
/// <param name="Box289TotalDeductions">The total deductions (box 289).</param>
/// <param name="Box299TaxableTurnover">The taxable turnover (box 299).</param>
/// <param name="Box399TotalOutputTax">The total tax due (box 399).</param>
/// <param name="Box479TotalInputTax">The total input tax deduction (box 479).</param>
/// <param name="Box500PayableAmount">The amount payable (box 500).</param>
/// <param name="Box510CreditAmount">The credit (box 510).</param>
/// <param name="GrossTurnover">The gross turnover.</param>
/// <param name="InvoicedVatTotal">The VAT that was invoiced.</param>
/// <param name="ForfeitedInputVat">The forfeited input VAT.</param>
/// <param name="SssRevenueAdjustment">The flat rate revenue adjustment.</param>
/// <param name="BezugsteuerBase">The base of the reverse-charge services.</param>
/// <param name="BezugsteuerTax">The tax of the reverse-charge services.</param>
/// <param name="AdjustmentsBox410">The adjustments of box 410.</param>
/// <param name="AdjustmentsBox415">The adjustments of box 415.</param>
/// <param name="AdjustmentsBox420">The adjustments of box 420.</param>
/// <param name="AfcBoxes">The form and its boxes.</param>
/// <param name="QuadraturaPassed">Whether every blocking quadratura check passed.</param>
/// <param name="QuadraturaReport">The quadratura report.</param>
/// <param name="ReconciliationLines">The reconciliation lines.</param>
/// <param name="FinalizedAt">The instant the return was finalized (ISO 8601).</param>
/// <param name="SubmittedAt">The instant the return was submitted (ISO 8601).</param>
/// <param name="SuissetaxReference">The reference of the Federal Tax Administration.</param>
public sealed record SwissVatDeclarationDto(
    Guid Id,
    int FiscalYear,
    string PeriodType,
    int PeriodNumber,
    string PeriodLabel,
    string PeriodFrom,
    string PeriodTo,
    string AccountingMethod,
    string ConsiderationBasis,
    string Currency,
    string Status,
    string? DeclarationForm,
    [property: JsonPropertyName("box_200_total_turnover")] string Box200TotalTurnover,
    [property: JsonPropertyName("box_289_total_deductions")] string Box289TotalDeductions,
    [property: JsonPropertyName("box_299_taxable_turnover")] string Box299TaxableTurnover,
    [property: JsonPropertyName("box_399_total_output_tax")] string Box399TotalOutputTax,
    [property: JsonPropertyName("box_479_total_input_tax")] string Box479TotalInputTax,
    [property: JsonPropertyName("box_500_payable_amount")] string Box500PayableAmount,
    [property: JsonPropertyName("box_510_credit_amount")] string Box510CreditAmount,
    string GrossTurnover,
    string InvoicedVatTotal,
    string ForfeitedInputVat,
    string SssRevenueAdjustment,
    string BezugsteuerBase,
    string BezugsteuerTax,
    [property: JsonPropertyName("adjustments_box_410")] string AdjustmentsBox410,
    [property: JsonPropertyName("adjustments_box_415")] string AdjustmentsBox415,
    [property: JsonPropertyName("adjustments_box_420")] string AdjustmentsBox420,
    JsonElement AfcBoxes,
    bool QuadraturaPassed,
    JsonElement QuadraturaReport,
    JsonElement ReconciliationLines,
    string? FinalizedAt,
    string? SubmittedAt,
    string? SuissetaxReference)
{
    /// <summary>
    /// Builds the DTO of a return.
    /// </summary>
    /// <param name="swissReturn">The return.</param>
    /// <returns>The DTO.</returns>
    public static SwissVatDeclarationDto From(SwissVatReturn swissReturn)
    {
        ArgumentNullException.ThrowIfNull(swissReturn);
        var boxes = SwissVatReturnJson.Document(swissReturn.AfcBoxesJson, "{}");
        return new SwissVatDeclarationDto(
            swissReturn.Id,
            swissReturn.FiscalYear,
            swissReturn.PeriodType,
            swissReturn.PeriodNumber,
            swissReturn.PeriodLabel,
            LedgerDateFormat.Day(swissReturn.PeriodFrom),
            LedgerDateFormat.Day(swissReturn.PeriodTo),
            swissReturn.AccountingMethod,
            swissReturn.ConsiderationBasis,
            swissReturn.Currency,
            swissReturn.Status,
            boxes.TryGetProperty("form", out var form) && form.ValueKind == JsonValueKind.String ? form.GetString() : null,
            VatSettlementDto.Two(swissReturn.Box200TotalTurnover),
            VatSettlementDto.Two(swissReturn.Box289TotalDeductions),
            VatSettlementDto.Two(swissReturn.Box299TaxableTurnover),
            VatSettlementDto.Two(swissReturn.Box399TotalOutputTax),
            VatSettlementDto.Two(swissReturn.Box479TotalInputTax),
            VatSettlementDto.Two(swissReturn.Box500PayableAmount),
            VatSettlementDto.Two(swissReturn.Box510CreditAmount),
            VatSettlementDto.Two(swissReturn.GrossTurnover),
            VatSettlementDto.Two(swissReturn.InvoicedVatTotal),
            VatSettlementDto.Two(swissReturn.ForfeitedInputVat),
            VatSettlementDto.Two(swissReturn.SssRevenueAdjustment),
            VatSettlementDto.Two(swissReturn.BezugsteuerBase),
            VatSettlementDto.Two(swissReturn.BezugsteuerTax),
            VatSettlementDto.Two(swissReturn.AdjustmentsBox410),
            VatSettlementDto.Two(swissReturn.AdjustmentsBox415),
            VatSettlementDto.Two(swissReturn.AdjustmentsBox420),
            boxes,
            swissReturn.QuadraturaPassed,
            SwissVatReturnJson.Document(swissReturn.QuadraturaReportJson, "{}"),
            SwissVatReturnJson.Document(swissReturn.ReconciliationLinesJson, "[]"),
            LedgerDateFormat.Instant(swissReturn.FinalizedAt),
            LedgerDateFormat.Instant(swissReturn.SubmittedAt),
            swissReturn.SuissetaxReference);
    }
}
