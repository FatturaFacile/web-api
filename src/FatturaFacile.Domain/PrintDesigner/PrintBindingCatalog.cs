// <copyright file="PrintBindingCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>
/// The standard data bindings a template may use ({{Document.Customer.VatNumber}}). The rows are seeded as system binding fields; this class is
/// the single source of the paths the expression validator accepts besides the custom calculated fields of the company.
/// </summary>
public static class PrintBindingCatalog
{
    /// <summary>The marker of a field that applies to every document type.</summary>
    public const string AllDocuments = "*";

    private static readonly string[] Commercial =
    [
        PrintDocumentTypes.Invoice, PrintDocumentTypes.Quote, PrintDocumentTypes.DeliveryNoteDdt, PrintDocumentTypes.DunningLetter, PrintDocumentTypes.FuneralPoster,
    ];

    private static readonly string[] CommercialLines = ["Line.Quantity", "Line.Description", "Line.Unit", "Line.Position"];

    private static readonly string[] Priced = [PrintDocumentTypes.Invoice, PrintDocumentTypes.Quote, PrintDocumentTypes.DunningLetter];

    private static readonly string[] Everything = [AllDocuments];

    private static readonly string[] Ddt = [PrintDocumentTypes.DeliveryNoteDdt];

    /// <summary>Gets the categories of the tree of fields, in display order.</summary>
    public static IReadOnlyList<string> Categories { get; } =
        ["header", "customer", "company", "lines", "vat", "totals", "transport", "payment", "legal", "page", "label", "payslip", "captions", "calculated"];

    /// <summary>Gets the captions the engine prints in the language of the recipient ({{Caption.Total}}).</summary>
    public static IReadOnlyList<string> Captions { get; } =
    [
        "Invoice", "Quote", "DeliveryNote", "DunningLetter", "Payslip", "Date", "DueDate", "Number", "Customer", "VatNumber", "TaxCode", "SdiCode", "Pec", "Net", "Tax",
        "Total", "AmountDue", "PaymentTerms", "PaymentMethod", "Notes", "Recipient", "TransportReason", "GoodsAppearance", "PackagesCount", "GrossWeight", "NetWeight",
        "StartDateTime", "Port", "Carrier", "Employee", "Period", "GrossPay", "Deductions", "NetPay", "Quantity", "Sku", "ShipTo", "Tracking", "Iban", "DunningText",
        "Position", "Description", "Unit", "UnitPrice", "VatRate", "Taxable", "Driver",
    ];

    /// <summary>Gets the standard fields.</summary>
    public static IReadOnlyList<PrintBindingDefinition> Definitions { get; } = Build();

    /// <summary>Gets every standard path.</summary>
    public static IReadOnlySet<string> Paths { get; } = Definitions.Select(definition => definition.Path).ToHashSet(StringComparer.Ordinal);

    /// <summary>Builds the translation key of a field: Document.Customer.VatNumber becomes PRINTD.FIELD.Document_Customer_VatNumber.</summary>
    /// <param name="path">The data path.</param>
    /// <returns>The key.</returns>
    public static string TranslationKey(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        return "PRINTD.FIELD." + path.Replace('.', '_');
    }

    private static List<PrintBindingDefinition> Build()
    {
        const string text = PrintFieldDataTypes.Text;
        const string currency = PrintFieldDataTypes.Currency;
        const string number = PrintFieldDataTypes.Number;
        const string date = PrintFieldDataTypes.Date;
        var rows = new List<PrintBindingDefinition>();

        void Add(string path, string category, string type, IReadOnlyList<string> documents) => rows.Add(new PrintBindingDefinition(path, category, type, documents));

        foreach (var (path, type) in new (string, string)[]
        {
            ("Document.Number", text), ("Document.Date", date), ("Document.DueDate", date), ("Document.Type", text), ("Document.Currency", text),
            ("Document.Language", text), ("Document.Notes", PrintFieldDataTypes.HtmlRichText), ("Document.Reference", text),
            ("Document.SplitPayment", PrintFieldDataTypes.Boolean), ("Document.StampDuty", PrintFieldDataTypes.Boolean), ("Document.ReverseCharge", PrintFieldDataTypes.Boolean),
        })
        {
            Add(path, "header", type, Commercial);
        }

        foreach (var field in new[] { "Name", "VatNumber", "TaxCode", "SdiCode", "Pec", "Address", "Zip", "City", "Country", "Email" })
        {
            Add("Document.Customer." + field, "customer", text, Commercial);
        }

        foreach (var field in new[] { "Name", "VatNumber", "Address", "Zip", "City", "Country", "Phone", "Email" })
        {
            Add("Company." + field, "company", text, Everything);
        }

        Add("Brand.Name", "company", text, Everything);
        Add("Brand.Logo", "company", PrintFieldDataTypes.Image, Everything);
        Add("Brand.SecondaryLogo", "company", PrintFieldDataTypes.Image, Everything);
        Add("Brand.IbanChf", "company", text, Everything);
        Add("Brand.IbanEur", "company", text, Everything);
        Add("Brand.QrIban", "company", text, Everything);

        foreach (var (path, type) in new (string, string)[]
        {
            ("Line.Position", number), ("Line.Description", text), ("Line.Quantity", number), ("Line.Unit", text), ("Line.UnitPrice", currency),
            ("Line.TaxRate", number), ("Line.Discount", number), ("Line.Total", currency), ("Line.Natura", text),
        })
        {
            Add(path, "lines", type, CommercialLines.Contains(path, StringComparer.Ordinal) ? Commercial : Priced);
        }

        Add("Line.Batch", "lines", text, Ddt);
        foreach (var (path, type) in new (string, string)[] { ("Vat.Description", text), ("Vat.Rate", number), ("Vat.Taxable", currency), ("Vat.Tax", currency), ("Vat.Natura", text) })
        {
            Add(path, "vat", type, Priced);
        }

        foreach (var field in new[] { "Net", "Discount", "Tax", "GrandTotal", "StampDutyAmount", "WithholdingAmount", "AmountDue" })
        {
            Add("Document.Totals." + field, "totals", currency, Priced);
        }

        foreach (var (path, type) in new (string, string)[]
        {
            ("Transport.Reason", text), ("Transport.GoodsAppearance", text), ("Transport.PackagesCount", number), ("Transport.GrossWeight", number),
            ("Transport.NetWeight", number), ("Transport.StartDateTime", date), ("Transport.Port", text), ("Transport.Carrier", text),
            ("Transport.LicensePlate", text), ("Transport.DestinationAddress", text),
        })
        {
            Add(path, "transport", type, Ddt);
        }

        foreach (var (path, type) in new (string, string)[]
        {
            ("Document.Payment.Method", text), ("Document.Payment.Terms", text), ("Document.Payment.Iban", text), ("Document.Payment.Reference", text),
            ("Payment.QrBill", PrintFieldDataTypes.QrCode), ("Payment.Qr", PrintFieldDataTypes.QrCode),
        })
        {
            Add(path, "payment", type, Priced);
        }

        foreach (var path in new[] { "Legal.CourtesyDisclaimer", "Legal.SplitPaymentNotice", "Legal.StampDutyNotice" })
        {
            Add(path, "legal", text, Priced);
        }

        foreach (var (path, type) in new (string, string)[] { ("Page.Number", number), ("Page.Total", number), ("Page.BroughtForwardLabel", text), ("Page.CarriedForwardLabel", text) })
        {
            Add(path, "page", type, Everything);
        }

        string[] zpl = [PrintDocumentTypes.ZplLabel];
        foreach (var (path, type) in new (string, string)[]
        {
            ("Label.Sku", text), ("Label.Description", text), ("Label.Barcode", PrintFieldDataTypes.Barcode), ("Label.Quantity", number),
            ("Label.ShipToName", text), ("Label.ShipToAddress", text), ("Label.TrackingCode", text),
        })
        {
            Add(path, "label", type, zpl);
        }

        string[] payslip = [PrintDocumentTypes.Payslip];
        foreach (var (path, type) in new (string, string)[]
        {
            ("Payslip.EmployeeName", text), ("Payslip.EmployeeCode", text), ("Payslip.Period", text), ("Payslip.Gross", currency),
            ("Payslip.Deductions", currency), ("Payslip.Net", currency), ("Payslip.PaymentDate", date),
        })
        {
            Add(path, "payslip", type, payslip);
        }

        foreach (var caption in Captions)
        {
            Add("Caption." + caption, "captions", text, Everything);
        }

        return rows;
    }
}
