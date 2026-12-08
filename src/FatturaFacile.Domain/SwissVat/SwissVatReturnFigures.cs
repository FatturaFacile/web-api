// <copyright file="SwissVatReturnFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SwissVat;

/// <summary>
/// The figures a calculation stores in a Swiss VAT return: the method and basis it was calculated with, the boxes of the Federal
/// Tax Administration form, the totals, the adjustment boxes and the JSON documents of the boxes, the quadratura report and the
/// reconciliation lines.
/// </summary>
/// <param name="AccountingMethod">The accounting method ("effective" or "saldosteuersatz").</param>
/// <param name="ConsiderationBasis">The consideration basis ("agreed" or "received").</param>
/// <param name="Box200TotalTurnover">The total consideration (box 200).</param>
/// <param name="Box289TotalDeductions">The total deductions (box 289).</param>
/// <param name="Box299TaxableTurnover">The taxable turnover (box 299).</param>
/// <param name="Box399TotalOutputTax">The total tax due (box 399).</param>
/// <param name="Box479TotalInputTax">The total input tax deduction (box 479).</param>
/// <param name="Box500PayableAmount">The amount payable (box 500).</param>
/// <param name="Box510CreditAmount">The credit in favour of the taxable person (box 510).</param>
/// <param name="GrossTurnover">The gross turnover.</param>
/// <param name="InvoicedVatTotal">The VAT that was invoiced.</param>
/// <param name="ForfeitedInputVat">The input VAT that is forfeited (flat rate method).</param>
/// <param name="SssRevenueAdjustment">The flat rate revenue adjustment.</param>
/// <param name="BezugsteuerBase">The base of the reverse-charge services.</param>
/// <param name="BezugsteuerTax">The tax of the reverse-charge services.</param>
/// <param name="AdjustmentsBox410">The adjustments reported in box 410.</param>
/// <param name="AdjustmentsBox415">The adjustments reported in box 415.</param>
/// <param name="AdjustmentsBox420">The adjustments reported in box 420.</param>
/// <param name="AfcBoxesJson">The JSON document of the form and its boxes.</param>
/// <param name="QuadraturaPassed">Whether every blocking quadratura check passed.</param>
/// <param name="QuadraturaReportJson">The JSON document of the quadratura report.</param>
/// <param name="ReconciliationLinesJson">The JSON array of the reconciliation lines.</param>
/// <param name="Currency">The currency of the return.</param>
public sealed record SwissVatReturnFigures(
    string AccountingMethod,
    string ConsiderationBasis,
    decimal Box200TotalTurnover,
    decimal Box289TotalDeductions,
    decimal Box299TaxableTurnover,
    decimal Box399TotalOutputTax,
    decimal Box479TotalInputTax,
    decimal Box500PayableAmount,
    decimal Box510CreditAmount,
    decimal GrossTurnover,
    decimal InvoicedVatTotal,
    decimal ForfeitedInputVat,
    decimal SssRevenueAdjustment,
    decimal BezugsteuerBase,
    decimal BezugsteuerTax,
    decimal AdjustmentsBox410,
    decimal AdjustmentsBox415,
    decimal AdjustmentsBox420,
    string AfcBoxesJson,
    bool QuadraturaPassed,
    string QuadraturaReportJson,
    string ReconciliationLinesJson,
    string Currency = SwissVatReturn.ReturnCurrency);
