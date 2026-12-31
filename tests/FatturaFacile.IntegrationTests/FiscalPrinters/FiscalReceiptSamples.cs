// <copyright file="FiscalReceiptSamples.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Domain.FiscalPrinters;

namespace FatturaFacile.IntegrationTests.FiscalPrinters;

/// <summary>Receipts and devices for the tests of the printer dialects.</summary>
public static class FiscalReceiptSamples
{
    public static ReceiptLine Coffee { get; } = new("Coffee & \"cake\"", 1m, 10m, 22m);

    public static ReceiptLine Water { get; } = new("Water", 2m, 5m, 10m);

    public static OriginalReceiptReference Original { get; } = new(Guid.CreateVersion7(), "RT<1>", new DateOnly(2026, 3, 1), 4, 17);

    public static FiscalPrinterDevice Device(string name = "Till 1") => new() { Name = name };

    public static PreparedReceipt Receipt(string documentType, decimal cash = 0m, decimal electronic = 0m, params ReceiptLine[] lines) =>
        new(new ReceiptDraft(documentType, lines), "IT", lines.Sum(l => l.Gross()), cash, electronic, []);

    /// <summary>A receipt with every optional part: reference, two departments, both tenders, lottery and tax code.</summary>
    /// <param name="documentType">The kind of document.</param>
    /// <returns>The receipt.</returns>
    public static PreparedReceipt Full(string documentType)
    {
        var receipt = Receipt(documentType, 13.20m, 10m, Coffee, Water);
        return receipt with
        {
            Draft = receipt.Draft with { Original = Original },
            LineDepartments = [3],
            LotteryCode = "ABC123",
            CustomerTaxId = "CF<01>",
            OriginalReferenceText = "Ref \"17\"",
        };
    }
}
