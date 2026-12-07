// <copyright file="SwissVatReconciliation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Enums;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Compares the figures of a calculation with the VAT accounts of the general ledger: the VAT that was invoiced against the output
/// VAT of the ledger and the input VAT of the return (without the reverse-charge tax) against the input VAT of the ledger. A
/// difference of up to 0.05 is rounding.
/// </summary>
public static class SwissVatReconciliation
{
    /// <summary>
    /// The code of the output VAT line.
    /// </summary>
    public const string OutputCode = "output_tax";

    /// <summary>
    /// The code of the input VAT line.
    /// </summary>
    public const string InputCode = "input_tax";

    /// <summary>
    /// The difference that is still a match.
    /// </summary>
    public const decimal Tolerance = 0.05m;

    /// <summary>
    /// Builds the reconciliation lines.
    /// </summary>
    /// <param name="result">The calculation result.</param>
    /// <param name="flow">The flows of the ledger.</param>
    /// <returns>The output line and the input line.</returns>
    public static IReadOnlyList<SwissVatReconciliationLineDto> Build(SwissVatCalculationResult result, SwissVatLedgerFlow flow)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(flow);
        var returnInput = result.Method == SwissVatMethod.Saldosteuersatz
            ? result.ForfeitedInputVat
            : Amount(result, "400") + Amount(result, "405") - result.BezugsteuerTax;
        return
        [
            Line(OutputCode, "Invoiced VAT against the output VAT accounts", result.InvoicedVatTotal, flow.OutputTax),
            Line(InputCode, "Input VAT against the input VAT accounts", returnInput, flow.InputTax),
        ];
    }

    private static decimal Amount(SwissVatCalculationResult result, string code) =>
        result.Boxes.FirstOrDefault(b => string.Equals(b.Code, code, StringComparison.Ordinal))?.Amount ?? 0m;

    private static SwissVatReconciliationLineDto Line(string code, string label, decimal returnAmount, decimal ledgerAmount)
    {
        var difference = Math.Round(ledgerAmount - returnAmount, 2, MidpointRounding.AwayFromZero);
        return new SwissVatReconciliationLineDto(code, label, Two(returnAmount), Two(ledgerAmount), Two(difference), Math.Abs(difference) <= Tolerance);
    }

    private static string Two(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);
}
