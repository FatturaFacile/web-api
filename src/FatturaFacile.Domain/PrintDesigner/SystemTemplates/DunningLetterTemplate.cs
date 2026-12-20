// <copyright file="DunningLetterTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using static FatturaFacile.Domain.PrintDesigner.PrintLayoutBuilder;

namespace FatturaFacile.Domain.PrintDesigner.SystemTemplates;

/// <summary>The A4 payment reminder: the text of the reminder, the open invoice, its due date, the amount due and the account to pay it to.</summary>
public static class DunningLetterTemplate
{
    private const double TableLimit = 185d;
    private const double ContentLimit = 287d;

    /// <summary>Builds the template.</summary>
    /// <returns>The template.</returns>
    public static PrintSystemTemplateDefinition Build()
    {
        List<JsonObject> elements = [.. PrintSystemHeader.Blocks(withCustomerIds: false)];
        elements.Add(Text("title", new PrintArea(15d, 72d, 180d, 9d), "{{Caption.DunningLetter}}", 14d, bold: true));
        elements.Add(Text("reminder", new PrintArea(15d, 86d, 180d, 22d), "{{Caption.DunningText}}", 10d));
        elements.Add(Table(
            "lines",
            new PrintArea(15d, 115d, 180d, TableLimit - 115d),
            9d,
            ContentLimit - TableLimit,
            ("Line.Position", "{{Caption.Position}}", 10d),
            ("Line.Description", "{{Caption.Description}}", 120d),
            ("Line.Total", "{{Caption.Total}}", 50d)));
        elements.Add(Text("due_date", new PrintArea(15d, 190d, 100d, 6d), "{{Caption.DueDate}}: {{Document.DueDate}}", 10d).OnLastPage());
        elements.Add(Text("amount_due", new PrintArea(15d, 198d, 180d, 8d), "{{Caption.AmountDue}}: {{Document.Currency}} {{Document.Totals.AmountDue}}", 12d, bold: true).OnLastPage());
        elements.Add(Text("account", new PrintArea(15d, 210d, 180d, 6d), "{{Caption.Iban}}: {{Brand.IbanChf}}", 10d).OnLastPage());
        elements.Add(Text("reference", new PrintArea(15d, 217d, 180d, 6d), "{{Document.Reference}}", 9d).OnLastPage());
        return new PrintSystemTemplateDefinition(
            PrintSystemTemplateCatalog.DunningLetter,
            PrintDocumentTypes.DunningLetter,
            PrintPageSizes.A4,
            PrintOrientations.Portrait,
            CustomWidthMm: null,
            CustomHeightMm: null,
            Layout([.. elements]),
            []);
    }
}
