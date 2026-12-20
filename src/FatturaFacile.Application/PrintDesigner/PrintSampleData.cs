// <copyright file="PrintSampleData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Application.SwissFiscal;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// The invented document a preview is rendered with when no stored document is picked: every document type has its own sample, with the company,
/// the customer and, for the commercial documents, a valid Swiss QR-bill (the SIX sample account and QR reference).
/// </summary>
public static class PrintSampleData
{
    private const string SampleQrIban = "CH4431999123000889012";
    private const string SampleQrReference = "210000000003139471430009017";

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
            ["Company.VatNumber"] = "CHE-987.654.321 MWST",
            ["Company.Address"] = "Via Esempio 10",
            ["Company.Zip"] = "6900",
            ["Company.City"] = "Lugano",
            ["Company.Country"] = "CH",
            ["Company.Phone"] = "+41 91 000 00 00",
            ["Company.Email"] = "info@example.com",
            ["Brand.Name"] = "Fattura Facile SA",
            ["Brand.IbanChf"] = "CH93 0076 2011 6238 5295 7",
            ["Brand.IbanEur"] = "CH93 0076 2011 6238 5295 7",
            ["Brand.QrIban"] = "CH44 3199 9123 0008 8901 2",
            ["Document.Totals.Net"] = "300.00",
            ["Document.Totals.Tax"] = "24.30",
            ["Document.Totals.GrandTotal"] = "324.30",
            ["Document.Totals.AmountDue"] = "324.30",
            ["Document.Payment.Method"] = "Bank transfer",
            ["Document.Payment.Terms"] = "30 days",
            ["Document.Payment.Iban"] = "CH93 0076 2011 6238 5295 7",
            ["Legal.CourtesyDisclaimer"] = ItalianCourtesyDdtComplianceStrategy.Disclaimer,
            ["Legal.SplitPaymentNotice"] = string.Empty,
            ["Legal.StampDutyNotice"] = string.Empty,
            ["Vat.Rate"] = "8.1 %",
            ["Vat.Description"] = "8.1 %",
            ["Vat.Taxable"] = "300.00",
            ["Vat.Tax"] = "24.30",
            ["Vat.Natura"] = string.Empty,
            ["Transport.Reason"] = "Sale",
            ["Transport.GoodsAppearance"] = "Boxes",
            ["Transport.PackagesCount"] = "2",
            ["Transport.GrossWeight"] = "12.5",
            ["Transport.NetWeight"] = "11.8",
            ["Transport.StartDateTime"] = "16.03.2026 08:30",
            ["Transport.Port"] = "Carriage paid",
            ["Transport.Carrier"] = "Sample Transport SA",
            ["Transport.LicensePlate"] = "TI 123456",
            ["Transport.DestinationAddress"] = "Via Sample 1, 6900 Lugano",
            ["Label.Sku"] = "SKU-0001",
            ["Label.Description"] = "Sample article",
            ["Label.Barcode"] = "4006381333931",
            ["Label.Quantity"] = "1",
            ["Label.ShipToName"] = "Sample Customer AG",
            ["Label.ShipToAddress"] = "Via Sample 1\n6900 Lugano\nSwitzerland",
            ["Label.TrackingCode"] = "1Z999AA10123456784",
            ["Page.Number"] = "1",
            ["Page.Total"] = "1",
        };
        IReadOnlyList<IReadOnlyDictionary<string, string>> lines =
        [
            Line(1, "Sample service", 2m, "pc", 100m),
            Line(2, "Sample product", 1m, "pc", 100m),
        ];
        lines = Specialise(documentType, values, lines);
        return new PrintRenderData(values, lines, language) { QrBill = QrBillFor(documentType) };
    }

    private static IReadOnlyList<IReadOnlyDictionary<string, string>> Specialise(string documentType, Dictionary<string, string> values, IReadOnlyList<IReadOnlyDictionary<string, string>> lines)
    {
        switch (documentType)
        {
            case PrintDocumentTypes.Quote:
                values["Document.Notes"] = "This quote is valid until the date shown. Prices exclude delivery.";
                return lines;
            case PrintDocumentTypes.DunningLetter:
                values["Document.Reference"] = "Invoice 2026-0001";
                return [Line(1, "Invoice 2026-0001 of 15.03.2026", 1m, "pc", 324.30m)];
            case PrintDocumentTypes.Payslip:
                values["Payslip.EmployeeName"] = "Giulia Bianchi";
                values["Payslip.EmployeeCode"] = "E-0042";
                values["Payslip.Period"] = "03.2026";
                values["Payslip.Gross"] = "5'200.00";
                values["Payslip.Deductions"] = "1'040.00";
                values["Payslip.Net"] = "4'160.00";
                values["Payslip.PaymentDate"] = "25.03.2026";
                return [];
            case PrintDocumentTypes.FuneralPoster:
                values["Document.Customer.Name"] = "Maria Rossi";
                values["Document.Date"] = "12.03.2026";
                values["Document.Notes"] = "<p>With deep sorrow the family announces the passing of a beloved mother and grandmother.</p><p>The funeral will take place in the parish church.</p>";
                return [];
            case PrintDocumentTypes.ZplLabel:
                return [];
            default:
                return lines;
        }
    }

    private static PrintQrBillData? QrBillFor(string documentType)
    {
        if (documentType is not (PrintDocumentTypes.Invoice or PrintDocumentTypes.Quote or PrintDocumentTypes.DunningLetter))
        {
            return null;
        }

        var creditor = new SwissQrBillAddress("Fattura Facile SA", "Via Esempio", "10", "6900", "Lugano", "CH");
        var debtor = new SwissQrBillAddress("Sample Customer AG", "Via Sample", "1", "6900", "Lugano", "CH");
        var request = new SwissQrBillRequest(SampleQrIban, creditor, 324.30m, "CHF", debtor, "QRR", SampleQrReference, "Invoice 2026-0001");
        return new PrintQrBillData(request, QrBillRules.Payload(request, billInformation: null));
    }

    private static Dictionary<string, string> Line(int position, string description, decimal quantity, string unit, decimal price) => new(StringComparer.Ordinal)
    {
        ["Line.Position"] = position.ToString(CultureInfo.InvariantCulture),
        ["Line.Description"] = description,
        ["Line.Quantity"] = PrintValueFormat.Quantity(quantity),
        ["Line.Unit"] = unit,
        ["Line.UnitPrice"] = PrintValueFormat.Money(price),
        ["Line.TaxRate"] = "8.1",
        ["Line.Natura"] = string.Empty,
        ["Line.Batch"] = "B-2026-01",
        ["Line.Total"] = PrintValueFormat.Money(quantity * price),
    };
}
