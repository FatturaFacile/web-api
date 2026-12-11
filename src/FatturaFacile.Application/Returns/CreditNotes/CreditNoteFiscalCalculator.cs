// <copyright file="CreditNoteFiscalCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.CustomerReturns;
using FatturaFacile.Domain.Returns;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Returns.CreditNotes;

/// <summary>
/// The fiscal arithmetic of the credit note of a return (Laravel "CreditNoteFiscalControlService"): the Italian limit of one year
/// to recover the VAT of a commercial return (Art. 26 DPR 633/72), the lines and the totals.
/// </summary>
public static class CreditNoteFiscalCalculator
{
    /// <summary>The VAT nature of a credit note without VAT recovery.</summary>
    public const string NaturaWithoutRecovery = "N2.2";

    /// <summary>The Italian document type of a credit note.</summary>
    public const string ItalianCreditNoteType = "TD04";

    /// <summary>The warning code of a commercial return past the year.</summary>
    public const string ItalianWarning = "IT_ART26_OVER_ONE_YEAR_N2_2";

    /// <summary>The warning code of a Swiss credit note.</summary>
    public const string SwissWarning = "CH_ART41_LIVA_TRACEABILITY";

    /// <summary>Gets the reason codes that are a commercial agreement even when the company has no reason code of that name.</summary>
    public static IReadOnlyList<string> CommercialReasonCodes { get; } =
        ["right_of_withdrawal", "commercial_return", "changed_mind", "not_as_described", "wrong_item", "wrong_shipment", "other"];

    /// <summary>
    /// Determines whether the return is a commercial agreement.
    /// </summary>
    /// <param name="reasonCode">The reason code of the return.</param>
    /// <param name="reason">The reason code record, if the company has it.</param>
    /// <returns><see langword="true"/> for a commercial agreement.</returns>
    public static bool IsCommercial(string reasonCode, ReturnReasonCode? reason) =>
        CommercialReasonCodes.Contains(reasonCode, StringComparer.Ordinal) || reason?.IsDefect == false;

    /// <summary>
    /// Determines whether more than a year passed since the invoice.
    /// </summary>
    /// <param name="invoiceDate">The date of the invoice.</param>
    /// <param name="creditDate">The date of the credit note.</param>
    /// <returns><see langword="true"/> past the year.</returns>
    public static bool OverOneYear(DateOnly invoiceDate, DateOnly creditDate) => invoiceDate.AddYears(1) < creditDate;

    /// <summary>
    /// Computes the lines of the credit note and its totals.
    /// </summary>
    /// <param name="lines">The lines of the return.</param>
    /// <param name="withoutRecovery">Whether the VAT is not recovered (every line at 0% with the nature).</param>
    /// <param name="restockingFee">The restocking fee, subtracted from the net total.</param>
    /// <returns>The lines and the totals.</returns>
    public static (IReadOnlyList<CreditNoteProposedLineDto> Lines, CreditNoteTotalsDto Totals) Compute(IReadOnlyList<CustomerReturnLine> lines, bool withoutRecovery, decimal restockingFee)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var proposed = new List<CreditNoteProposedLineDto>(lines.Count);
        var net = 0m;
        var vat = 0m;
        foreach (var line in lines)
        {
            var quantity = line.QuantityInspected > 0 ? line.QuantityInspected : line.Quantity;
            var lineNet = ReturnEligibilityCalculator.Cents(quantity * line.UnitPrice);
            var rate = withoutRecovery ? 0m : ReturnEligibilityCalculator.Cents(line.TaxRate);
            var lineVat = ReturnEligibilityCalculator.Cents(lineNet * rate / 100m);
            net += lineNet;
            vat += lineVat;
            proposed.Add(new CreditNoteProposedLineDto(line.ProductId, line.Description, quantity, line.UnitPrice, rate, withoutRecovery ? NaturaWithoutRecovery : null, lineNet, lineVat));
        }

        if (restockingFee > 0)
        {
            net -= ReturnEligibilityCalculator.Cents(restockingFee);
        }

        var totalNet = ReturnEligibilityCalculator.Cents(net);
        var totalVat = ReturnEligibilityCalculator.Cents(vat);
        return (proposed, new CreditNoteTotalsDto(totalNet, totalVat, ReturnEligibilityCalculator.Cents(totalNet + totalVat)));
    }

    /// <summary>
    /// Gets the jurisdiction of an invoice in capitals.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <returns>"IT" or "CH".</returns>
    public static string JurisdictionOf(Invoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return invoice.Jurisdiction.ToUpperInvariant();
    }
}
