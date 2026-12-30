// <copyright file="PrintSampleData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Domain.Banking;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>The sample document of the designer and the "qr" variables.</summary>
public static class PrintSampleData
{
    private const string QrIban = "CH4431999123000889012";
    private const string QrReference = "210000000003139471430009017";
    private const string Number = "2027/0042";

    /// <summary>Builds the sample variables.</summary>
    /// <param name="documentType">The document type.</param>
    /// <param name="language">The language.</param>
    /// <param name="documentFields">The custom fields of the document, with their label as sample value.</param>
    /// <param name="customerFields">The custom fields of the customer, with their label as sample value.</param>
    /// <returns>The variables.</returns>
    public static IDictionary<string, object?> Variables(
        string documentType,
        string language,
        IReadOnlyDictionary<string, object?> documentFields,
        IReadOnlyDictionary<string, object?> customerFields)
    {
        var consulting = string.Equals(language, "de", StringComparison.Ordinal) ? "Beratung" : "Consulenza";
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["_language"] = language,
            ["document"] = PrintMaps.Of(
                ("number", Number),
                ("type", documentType),
                ("date", "2027-03-15"),
                ("due_date", "2027-04-14"),
                ("valid_until", "2027-04-14"),
                ("currency", "CHF"),
                ("notes", string.Empty),
                ("custom_text", string.Empty),
                ("reference", "PO-1234")),
            ["tenant"] = PrintMaps.Of(
                ("name", "Acme SA"),
                ("vat_number", "CHE-123.456.789 IVA"),
                ("email", "info@example.com"),
                ("phone", "+41 91 000 00 00"),
                ("address_lines", PrintMaps.Address("Via Esempio", "1", "6900", "Lugano", "CH"))),
            ["customer"] = PrintMaps.Of(
                ("name", "Rossi & M\u00FCller GmbH"),
                ("address_lines", PrintMaps.Address("Musterstrasse", "12", "8000", "Z\u00FCrich", "CH")),
                ("vat_number", "CHE-987.654.321"),
                ("custom_fields", customerFields),
                ("custom_fields_display", customerFields),
                ("custom_field_labels", customerFields)),
            ["lines"] = new List<object?>
            {
                Line(consulting, 10m, 120m, 22m, 0m, 1200m),
                Line("Licenza software", 2m, 450m, 22m, 10m, 810m),
                Line("Trasporto", 1m, 35m, 8.1m, 0m, 35m),
            },
            ["totals"] = PrintMaps.Of(("net", 2045m), ("tax", 445.04m), ("gross", 2490.04m), ("due", 2490.04m), ("paid", 0m), ("balance", 2490.04m)),
            ["payment"] = PrintMaps.Of(("method", "Bonifico"), ("terms", "30 giorni"), ("bank_name", "Banca Esempio"), ("iban", QrIban)),
            ["custom"] = documentFields,
            ["branding"] = PrintMaps.Of(("footer", string.Empty)),
        };
    }

    /// <summary>Builds the sample QR-bill.</summary>
    /// <returns>The request.</returns>
    public static SwissQrBillRequest QrBill() => new(
        QrIban,
        new SwissQrBillAddress("Acme SA", "Via Esempio", "1", "6900", "Lugano", "CH"),
        2490.04m,
        "CHF",
        new SwissQrBillAddress("Rossi & M\u00FCller GmbH", "Musterstrasse", "12", "8000", "Z\u00FCrich", "CH"),
        QrBillReferenceTypes.QrReference,
        QrReference,
        Number);

    /// <summary>Builds the "qr" variables of a QR-bill.</summary>
    /// <param name="request">The bill.</param>
    /// <returns>The variables.</returns>
    public static IReadOnlyDictionary<string, object?> Qr(SwissQrBillRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return PrintMaps.Of(
            ("iban", request.Account),
            ("reference", request.Reference),
            ("currency", request.Currency),
            ("amount", request.Amount),
            ("message", request.UnstructuredMessage),
            ("creditor_lines", SwissQrBillSvgRenderer.AddressLines(request.Creditor).Cast<object?>().ToList()),
            ("debtor_lines", request.Debtor is null ? [] : SwissQrBillSvgRenderer.AddressLines(request.Debtor).Cast<object?>().ToList()));
    }

    private static IReadOnlyDictionary<string, object?> Line(string description, decimal quantity, decimal price, decimal tax, decimal discount, decimal total) => PrintMaps.Of(
        ("description", description),
        ("quantity", quantity),
        ("unit_price", price),
        ("tax_rate", tax),
        ("discount_percentage", discount),
        ("line_total", total));
}
