// <copyright file="ItalianCourtesyInvoiceTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using static FatturaFacile.Domain.PrintDesigner.PrintLayoutBuilder;

namespace FatturaFacile.Domain.PrintDesigner.SystemTemplates;

/// <summary>
/// The A4 courtesy copy of the FatturaPA electronic invoice: SDI code and PEC of the customer, the VAT nature of every line, the VAT breakdown, the
/// split payment and stamp duty notices and, in the protected 20 mm footer of every page, the legal disclaimer.
/// </summary>
public static class ItalianCourtesyInvoiceTemplate
{
    private const double TableLimit = 203d;
    private const double ContentLimit = 297d - 10d - PrintZoneTypes.CourtesyFooterHeightMm;
    private const double FooterTop = 297d - PrintZoneTypes.CourtesyFooterHeightMm + 1d;

    /// <summary>Builds the template.</summary>
    /// <returns>The template.</returns>
    public static PrintSystemTemplateDefinition Build()
    {
        List<JsonObject> elements = [.. PrintSystemHeader.Blocks(withCustomerIds: true)];
        elements.Add(Text("title", new PrintArea(15d, 72d, 180d, 9d), "{{Caption.Invoice}} {{Document.Number}}", 14d, bold: true));
        elements.Add(Table(
            "lines",
            new PrintArea(15d, 90d, 180d, TableLimit - 90d),
            8d,
            ContentLimit - TableLimit,
            ("Line.Description", "{{Caption.Description}}", 62d),
            ("Line.Quantity", "{{Caption.Quantity}}", 16d),
            ("Line.Unit", "{{Caption.Unit}}", 12d),
            ("Line.UnitPrice", "{{Caption.UnitPrice}}", 24d),
            ("Line.TaxRate", "{{Caption.VatRate}}", 14d),
            ("Line.Natura", "N", 16d),
            ("Line.Total", "{{Caption.Total}}", 30d)));
        elements.Add(Text("vat_rate_head", new PrintArea(15d, 205d, 25d, 5d), "{{Caption.VatRate}}", 8d, bold: true).OnLastPage());
        elements.Add(Text("vat_taxable_head", new PrintArea(42d, 205d, 33d, 5d), "{{Caption.Taxable}}", 8d, bold: true, align: "right").OnLastPage());
        elements.Add(Text("vat_tax_head", new PrintArea(78d, 205d, 30d, 5d), "{{Caption.Tax}}", 8d, bold: true, align: "right").OnLastPage());
        elements.Add(Text("vat_nature_head", new PrintArea(112d, 205d, 25d, 5d), "N", 8d, bold: true).OnLastPage());
        elements.Add(Text("vat_rate", new PrintArea(15d, 211d, 25d, 18d), "{{Vat.Rate}}", 9d).OnLastPage());
        elements.Add(Text("vat_taxable", new PrintArea(42d, 211d, 33d, 18d), "{{Vat.Taxable}}", 9d, align: "right").OnLastPage());
        elements.Add(Text("vat_tax", new PrintArea(78d, 211d, 30d, 18d), "{{Vat.Tax}}", 9d, align: "right").OnLastPage());
        elements.Add(Text("vat_nature", new PrintArea(112d, 211d, 25d, 18d), "{{Vat.Natura}}", 9d).OnLastPage());
        elements.Add(Text("totals_labels", new PrintArea(145d, 205d, 25d, 22d), "{{Caption.Net}}\n{{Caption.Tax}}\n{{Caption.Total}}\n{{Caption.AmountDue}}", 9d).OnLastPage());
        elements.Add(Text("totals_values", new PrintArea(170d, 205d, 25d, 22d), "{{Document.Totals.Net}}\n{{Document.Totals.Tax}}\n{{Document.Totals.GrandTotal}}\n{{Document.Totals.AmountDue}}", 9d, align: "right").OnLastPage());
        elements.Add(Text("split_payment_notice", new PrintArea(15d, 232d, 180d, 6d), "{{Legal.SplitPaymentNotice}}", 8d).OnLastPage());
        elements.Add(Text("stamp_duty_notice", new PrintArea(15d, 239d, 180d, 6d), "{{Legal.StampDutyNotice}}", 8d).OnLastPage());
        elements.Add(Text("payment", new PrintArea(15d, 246d, 180d, 8d), "{{Caption.PaymentMethod}}: {{Document.Payment.Method}}   {{Caption.Iban}}: {{Document.Payment.Iban}}", 9d).OnLastPage());
        elements.Add(LegalFooter("courtesy_disclaimer", new PrintArea(15d, FooterTop, 180d, 14d), "{{Legal.CourtesyDisclaimer}}", 7d));
        return new PrintSystemTemplateDefinition(
            PrintSystemTemplateCatalog.InvoiceItCourtesy,
            PrintDocumentTypes.Invoice,
            PrintPageSizes.A4,
            PrintOrientations.Portrait,
            CustomWidthMm: null,
            CustomHeightMm: null,
            Layout([.. elements]),
            [new PrintZoneSpec(PrintZoneTypes.ItalianCourtesyFooter)]);
    }
}
