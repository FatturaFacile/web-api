// <copyright file="QuoteTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using static FatturaFacile.Domain.PrintDesigner.PrintLayoutBuilder;

namespace FatturaFacile.Domain.PrintDesigner.SystemTemplates;

/// <summary>The A4 quote: the company, the customer, the lines over as many pages as they need, the totals and the notes on the last page.</summary>
public static class QuoteTemplate
{
    private const double TableLimit = 230d;
    private const double ContentLimit = 287d;

    /// <summary>Builds the template.</summary>
    /// <returns>The template.</returns>
    public static PrintSystemTemplateDefinition Build()
    {
        List<JsonObject> elements = [.. PrintSystemHeader.Blocks(withCustomerIds: false)];
        elements.Add(Text("title", new PrintArea(15d, 72d, 180d, 9d), "{{Caption.Quote}} {{Document.Number}}", 14d, bold: true));
        elements.Add(Table(
            "lines",
            new PrintArea(15d, 88d, 180d, TableLimit - 88d),
            9d,
            ContentLimit - TableLimit,
            ("Line.Position", "{{Caption.Position}}", 10d),
            ("Line.Description", "{{Caption.Description}}", 80d),
            ("Line.Quantity", "{{Caption.Quantity}}", 18d),
            ("Line.Unit", "{{Caption.Unit}}", 14d),
            ("Line.UnitPrice", "{{Caption.UnitPrice}}", 28d),
            ("Line.Total", "{{Caption.Total}}", 30d)));
        elements.Add(Text("valid_until", new PrintArea(15d, 235d, 100d, 6d), "{{Caption.DueDate}}: {{Document.DueDate}}", 9d).OnLastPage());
        elements.Add(Text("totals_labels", new PrintArea(120d, 235d, 40d, 16d), "{{Caption.Net}}\n{{Caption.Tax}}\n{{Caption.Total}}", 10d).OnLastPage());
        elements.Add(Text("totals_values", new PrintArea(160d, 235d, 35d, 16d), "{{Document.Totals.Net}}\n{{Document.Totals.Tax}}\n{{Document.Totals.GrandTotal}}", 10d, align: "right").OnLastPage());
        elements.Add(Text("terms", new PrintArea(15d, 254d, 180d, 6d), "{{Caption.PaymentTerms}}: {{Document.Payment.Terms}}", 9d).OnLastPage());
        elements.Add(RichText("notes", new PrintArea(15d, 262d, 180d, 22d), "{{Document.Notes}}", 9d).OnLastPage());
        return new PrintSystemTemplateDefinition(
            PrintSystemTemplateCatalog.QuoteStandard,
            PrintDocumentTypes.Quote,
            PrintPageSizes.A4,
            PrintOrientations.Portrait,
            CustomWidthMm: null,
            CustomHeightMm: null,
            Layout([.. elements]),
            []);
    }
}
