// <copyright file="SwissInvoiceTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using static FatturaFacile.Domain.PrintDesigner.PrintLayoutBuilder;

namespace FatturaFacile.Domain.PrintDesigner.SystemTemplates;

/// <summary>
/// The A4 invoice with the protected Swiss payment part (SIX Implementation Guidelines QR-bill): the lines stop above the totals, the totals and the
/// account of the euro invoices sit above the bottom 105 mm, and the payment part fills the bottom of the last page.
/// </summary>
public static class SwissInvoiceTemplate
{
    private const double BillTop = 192d;
    private const double TotalsTop = 166d;
    private const double TableLimit = 164d;
    private const double ContentLimit = 287d - PrintZoneTypes.QrBillHeightMm;

    /// <summary>Builds the template.</summary>
    /// <returns>The template.</returns>
    public static PrintSystemTemplateDefinition Build()
    {
        List<JsonObject> elements = [.. PrintSystemHeader.Blocks(withCustomerIds: false)];
        elements.Add(Text("title", new PrintArea(15d, 72d, 180d, 9d), "{{Caption.Invoice}} {{Document.Number}}", 14d, bold: true));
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
        elements.Add(Text("eur_account", new PrintArea(15d, TotalsTop, 95d, 10d), "{{Caption.Iban}}: {{Brand.IbanEur}}", 9d).VisibleIf("Document.Currency == 'EUR'").OnLastPage());
        elements.Add(Text("totals_labels", new PrintArea(120d, TotalsTop, 40d, 16d), "{{Caption.Net}}\n{{Caption.Tax}}\n{{Caption.Total}}", 10d).OnLastPage());
        elements.Add(Text("totals_values", new PrintArea(160d, TotalsTop, 35d, 16d), "{{Document.Totals.Net}}\n{{Document.Totals.Tax}}\n{{Document.Totals.GrandTotal}}", 10d, align: "right").OnLastPage());
        elements.Add(Text("terms", new PrintArea(15d, 183d, 180d, 8d), "{{Caption.PaymentTerms}}: {{Document.Payment.Terms}}", 9d).OnLastPage());
        elements.Add(SwissQrBill("qr_bill", BillTop));
        return new PrintSystemTemplateDefinition(
            PrintSystemTemplateCatalog.InvoiceSwissQr,
            PrintDocumentTypes.Invoice,
            PrintPageSizes.A4,
            PrintOrientations.Portrait,
            CustomWidthMm: null,
            CustomHeightMm: null,
            Layout([.. elements]),
            [new PrintZoneSpec(PrintZoneTypes.SwissQrBill)]);
    }
}
