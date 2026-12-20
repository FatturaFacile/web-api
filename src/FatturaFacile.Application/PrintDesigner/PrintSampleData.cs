// <copyright file="PrintSampleData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The invented document a preview is rendered with when no stored document is picked.</summary>
public static class PrintSampleData
{
    /// <summary>Builds the sample data of a document type.</summary>
    /// <param name="documentType">The document type.</param>
    /// <param name="language">The language of the document.</param>
    /// <returns>The data.</returns>
    public static PrintRenderData For(string documentType, string language)
    {
        ArgumentNullException.ThrowIfNull(documentType);
        ArgumentNullException.ThrowIfNull(language);
        var values = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Document.Number"] = "2026-0001",
            ["Document.Date"] = "15.03.2026",
            ["Document.DueDate"] = "14.04.2026",
            ["Document.Type"] = documentType,
            ["Document.Currency"] = "CHF",
            ["Document.Language"] = language,
            ["Document.Notes"] = "Sample notes",
            ["Document.Reference"] = "REF-001",
            ["Document.Customer.Name"] = "Sample Customer AG",
            ["Document.Customer.VatNumber"] = "CHE-123.456.789 MWST",
            ["Document.Customer.TaxCode"] = "SMPCST80A01H501Z",
            ["Document.Customer.SdiCode"] = "0000000",
            ["Document.Customer.Pec"] = "customer@pec.example",
            ["Document.Customer.Address"] = "Via Sample 1",
            ["Document.Customer.Zip"] = "6900",
            ["Document.Customer.City"] = "Lugano",
            ["Document.Customer.Country"] = "CH",
            ["Document.Customer.Email"] = "customer@example.com",
            ["Company.Name"] = "Fattura Facile SA",
            ["Document.Totals.Net"] = "300.00",
            ["Document.Totals.Tax"] = "24.30",
            ["Document.Totals.GrandTotal"] = "324.30",
            ["Document.Totals.AmountDue"] = "324.30",
            ["Document.Payment.Terms"] = "30 days",
            ["Transport.Reason"] = "Sale",
            ["Transport.GoodsAppearance"] = "Boxes",
            ["Transport.PackagesCount"] = "2",
            ["Label.Sku"] = "SKU-0001",
            ["Label.Description"] = "Sample article",
            ["Label.Barcode"] = "4006381333931",
            ["Label.Quantity"] = "1",
            ["Page.Number"] = "1",
            ["Page.Total"] = "1",
        };
        IReadOnlyList<IReadOnlyDictionary<string, string>> lines =
        [
            Line(1, "Sample service", 2m, "pc", 100m),
            Line(2, "Sample product", 1m, "pc", 100m),
        ];
        return new PrintRenderData(values, lines, language);
    }

    private static Dictionary<string, string> Line(int position, string description, decimal quantity, string unit, decimal price) => new(StringComparer.Ordinal)
    {
        ["Line.Position"] = position.ToString(CultureInfo.InvariantCulture),
        ["Line.Description"] = description,
        ["Line.Quantity"] = PrintValueFormat.Quantity(quantity),
        ["Line.Unit"] = unit,
        ["Line.UnitPrice"] = PrintValueFormat.Money(price),
        ["Line.TaxRate"] = "8.1",
        ["Line.Total"] = PrintValueFormat.Money(quantity * price),
    };
}
