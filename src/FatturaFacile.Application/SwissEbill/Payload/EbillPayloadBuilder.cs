// <copyright file="EbillPayloadBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Domain.SwissEbill;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.SwissEbill.Payload;

/// <summary>
/// Builds the structured SIX eBill XML of an invoice (Laravel "EbillPayloadBuilderService").
/// </summary>
/// <param name="pdfs">The courtesy PDF renderer.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The options.</param>
public sealed class EbillPayloadBuilder(IEbillCourtesyPdfRenderer pdfs, IDateTimeProvider clock, IOptions<SwissEbillOptions> options)
{
    private static readonly XNamespace Ns = EbillPayloadValidator.NamespaceUri;

    /// <summary>
    /// Builds and validates the payload.
    /// </summary>
    /// <param name="data">The invoice data.</param>
    /// <param name="setting">The issuer.</param>
    /// <param name="transmissionReference">The key of the transmission, repeated in the header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payload.</returns>
    /// <exception cref="EbillPayloadInvalidException">Data is missing, the payload is too large or breaks the schema.</exception>
    public Task<BuiltEbillPayload> BuildAsync(EbillInvoiceData data, EbillSetting setting, string transmissionReference, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(setting);
        ArgumentException.ThrowIfNullOrWhiteSpace(transmissionReference);
        var violations = EbillPreflight.Violations(data, setting);
        return violations.Count > 0
            ? throw new EbillPayloadInvalidException(violations)
            : BuildCoreAsync(data, setting, transmissionReference, cancellationToken);
    }

    private static string Number(decimal value, int decimals) =>
        value.ToString(string.Create(CultureInfo.InvariantCulture, $"F{decimals}"), CultureInfo.InvariantCulture);

    private static string Clean(string value)
    {
        var text = new StringBuilder(value.Length);
        for (var index = 0; index < value.Length;)
        {
            _ = Rune.DecodeFromUtf16(value.AsSpan(index), out var rune, out var consumed);
            index += consumed;
            _ = text.Append(IsXmlRune(rune) ? rune.ToString() : string.Empty);
        }

        return text.ToString();
    }

    private static bool IsXmlRune(Rune rune) => !rune.IsBmp || XmlConvert.IsXmlChar((char)rune.Value);

    private static XElement Element(string name, params object?[] content) => new(Ns + name, content);

    private static XElement Text(string name, string? value) => new(Ns + name, Clean(value ?? string.Empty));

    private static XElement? Optional(string name, string? value) => string.IsNullOrWhiteSpace(value) ? null : Text(name, value.Trim());

    private static XElement Biller(EbillInvoiceData data, EbillPaymentSlip slip)
    {
        var reference = Text("Reference", slip.Reference);
        reference.SetAttributeValue("type", slip.ReferenceType);
        return Element(
            "Biller",
            Text("Name", slip.Name),
            Text("UID", EbillUid.Normalize(data.Tenant!.UidNumber)),
            Optional("VATNumber", data.Tenant.VatNumber),
            Element("Address", Optional("Street", slip.Street), Text("PostalCode", slip.PostalCode), Text("City", slip.City), Text("Country", slip.Country)),
            Element("PaymentAccount", Text("IBAN", slip.Iban), reference));
    }

    private static XElement Recipient(EbillInvoiceData data)
    {
        var contact = data.Contact!;
        var address = data.Address!;
        var country = string.IsNullOrWhiteSpace(address.Country) ? contact.Country : address.Country;
        return Element(
            "Recipient",
            Text("Name", EbillInvoiceData.DisplayName(contact)),
            Optional("UID", EbillUid.Normalize(contact.UidNumber)),
            Optional("Email", contact.Email),
            Element(
                "Address",
                Optional("Street", address.Street),
                Optional("HouseNumber", address.HouseNumber),
                Text("PostalCode", address.PostalCode.Trim()),
                Text("City", address.City.Trim()),
                Text("Country", (string.IsNullOrWhiteSpace(country) ? "CH" : country.Trim()).ToUpperInvariant())));
    }

    private static XElement Invoice(EbillInvoiceData data)
    {
        var invoice = data.Invoice;
        var lines = data.Items.Select((item, index) =>
        {
            var line = Element(
                "Line",
                Text("Description", string.IsNullOrWhiteSpace(item.Description) ? "-" : item.Description.Trim()),
                Text("Quantity", Number(item.Quantity, 4)),
                Text("UnitPrice", Number(item.UnitPrice, 4)),
                Text("DiscountPercent", Number(item.DiscountPercentage, 2)),
                Text("VatRate", Number(item.TaxRate, 2)),
                Text("NetAmount", Number(item.LineTotal, 2)));
            line.SetAttributeValue("pos", index + 1);
            return line;
        });
        var summary = data.Items.GroupBy(item => item.TaxRate).Select(group =>
        {
            var taxable = Math.Round(group.Sum(item => item.LineTotal), 2, MidpointRounding.AwayFromZero);
            var vat = Element(
                "Vat",
                Text("TaxableAmount", Number(taxable, 2)),
                Text("TaxAmount", Number(Math.Round(taxable * group.Key / 100m, 2, MidpointRounding.AwayFromZero), 2)));
            vat.SetAttributeValue("rate", Number(group.Key, 2));
            return vat;
        });
        return Element(
            "Invoice",
            Text("Number", invoice.InvoiceNumber),
            Text("IssueDate", invoice.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
            Text("DueDate", invoice.DueDate!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
            Text("Currency", invoice.Currency),
            Optional("PaymentTerms", invoice.PaymentTerms),
            Element("Lines", lines),
            Element("VatSummary", summary),
            Element("Totals", Text("Net", Number(invoice.TotalNet, 2)), Text("Tax", Number(invoice.TotalTax, 2)), Text("Gross", Number(invoice.TotalGross, 2))));
    }

    private async Task<BuiltEbillPayload> BuildCoreAsync(EbillInvoiceData data, EbillSetting setting, string transmissionReference, CancellationToken cancellationToken)
    {
        var contact = data.Contact!;
        var slip = EbillPaymentSlipResolver.Resolve(data.Tenant!, data.Invoice)!;
        var channel = contact.EbillChannelType is { } stored && EbillChannelTypes.All.Contains(stored, StringComparer.Ordinal)
            ? stored
            : EbillChannelTypes.B2cPrivate;
        var recipientId = contact.EbillRecipientId!.Trim();
        var pdf = setting.AttachCourtesyPdf ? await pdfs.RenderAsync(data, cancellationToken).ConfigureAwait(false) : null;
        var header = Element(
            "Header",
            Text("TransmissionId", transmissionReference),
            Text("BillerID", setting.BillerId),
            Text("RecipientID", recipientId),
            Text("Channel", string.Equals(channel, EbillChannelTypes.B2bEnterprise, StringComparison.Ordinal) ? "B2B" : "B2C"),
            Text("CreatedAt", clock.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture)));
        var root = Element("EbillInvoice", header, Biller(data, slip), Recipient(data), Invoice(data));
        root.SetAttributeValue("version", setting.DefaultEbinterfaceVersion);

        string? pdfSha = null;
        if (pdf is not null)
        {
            pdfSha = Convert.ToHexStringLower(SHA256.HashData(pdf.Content.Span));
            var embedded = Text("EmbeddedDocument", Convert.ToBase64String(pdf.Content.Span));
            embedded.SetAttributeValue("mimeType", "application/pdf");
            embedded.SetAttributeValue("filename", Clean(pdf.FileName));
            embedded.SetAttributeValue("sha256", pdfSha);
            embedded.SetAttributeValue("sizeBytes", pdf.Content.Length);
            root.Add(Element("AdditionalInformation", embedded));
        }

        var xml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + root.ToString(SaveOptions.DisableFormatting);
        var bytes = Encoding.UTF8.GetBytes(xml);
        if (bytes.Length > options.Value.MaxPayloadBytes)
        {
            throw new EbillPayloadInvalidException([new EbillViolation("payload_too_large", "payload")]);
        }

        var broken = EbillPayloadValidator.Violations(xml);
        return broken.Count > 0
            ? throw new EbillPayloadInvalidException(broken)
            : new BuiltEbillPayload(xml, Convert.ToHexStringLower(SHA256.HashData(bytes)), setting.BillerId!, recipientId, channel, setting.DefaultEbinterfaceVersion)
            {
                PdfSha256 = pdfSha,
                PdfSizeBytes = pdf?.Content.Length,
            };
    }
}
