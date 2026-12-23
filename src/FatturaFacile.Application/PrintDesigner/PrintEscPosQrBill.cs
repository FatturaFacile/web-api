// <copyright file="PrintEscPosQrBill.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Strategies.Swiss;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// The content of the Swiss payment part as one column of a receipt: the two halves of the slip cannot be laid side by side on 80 mm paper, so the
/// headings and values are listed under the QR code. This is a payment aid on a receipt, not the payment slip of the SIX layout.
/// </summary>
internal static class PrintEscPosQrBill
{
    /// <summary>Gets the lines printed above the QR code.</summary>
    /// <param name="bill">The bill.</param>
    /// <returns>The lines.</returns>
    public static IEnumerable<string> Title(PrintQrBillData bill) => [Label(bill, PrintQrBillLabels.PaymentPart)];

    /// <summary>Gets the lines printed under the QR code.</summary>
    /// <param name="bill">The bill.</param>
    /// <returns>The headings and values.</returns>
    public static IEnumerable<string> Details(PrintQrBillData bill)
    {
        ArgumentNullException.ThrowIfNull(bill);
        var request = bill.Request;
        var lines = new List<string>
        {
            Label(bill, PrintQrBillLabels.Currency) + ": " + request.Currency,
            Label(bill, PrintQrBillLabels.Amount) + ": " + (request.Amount is { } amount ? SwissQrBillSvgRenderer.FormatAmount(amount) : "____________"),
            string.Empty,
            Label(bill, PrintQrBillLabels.AccountPayableTo),
            SwissQrBillSvgRenderer.FormatIban(request.Account),
        };
        lines.AddRange(SwissQrBillSvgRenderer.AddressLines(request.Creditor));
        if (!string.Equals(request.ReferenceType, "NON", StringComparison.Ordinal))
        {
            Section(PrintQrBillLabels.Reference, [SwissQrBillSvgRenderer.FormatReference(request.ReferenceType, request.Reference)]);
        }

        if (!string.IsNullOrWhiteSpace(request.UnstructuredMessage))
        {
            Section(PrintQrBillLabels.AdditionalInformation, [request.UnstructuredMessage]);
        }

        Section(
            request.Debtor is null ? PrintQrBillLabels.PayableByNameAddress : PrintQrBillLabels.PayableBy,
            request.Debtor is { } debtor ? SwissQrBillSvgRenderer.AddressLines(debtor) : ["________________________", "________________________"]);
        return lines;

        void Section(string key, IEnumerable<string> values)
        {
            lines.Add(string.Empty);
            lines.Add(Label(bill, key));
            lines.AddRange(values);
        }
    }

    private static string Label(PrintQrBillData bill, string key) =>
        bill.Labels.TryGetValue(key, out var text) && text.Length > 0 ? text : PrintQrBillLabels.English(key);
}
