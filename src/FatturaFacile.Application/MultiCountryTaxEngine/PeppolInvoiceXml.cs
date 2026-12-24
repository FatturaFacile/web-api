// <copyright file="PeppolInvoiceXml.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Builds the UBL 2.1 tax and total section of an invoice from a resolution. It carries no parties or lines.</summary>
public static class PeppolInvoiceXml
{
    /// <summary>The Peppol BIS Billing 3.0 profile.</summary>
    public const string ProfileId = "urn:fdc:peppol.eu:2017:poacc:billing:01:1.0";

    private const string CustomizationId = "urn:cen.eu:en16931:2017#compliant#urn:fdc:peppol.eu:2017:poacc:billing:3.0";

    private static readonly XNamespace Invoice = "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2";
    private static readonly XNamespace Cac = "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2";
    private static readonly XNamespace Cbc = "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2";

    /// <summary>Builds the document.</summary>
    /// <param name="number">The invoice number.</param>
    /// <param name="issueDate">The issue date.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="resolution">The resolution.</param>
    /// <returns>The document and its digest.</returns>
    public static PeppolXmlDto Build(string number, DateOnly issueDate, string currency, TaxResolutionDto resolution)
    {
        ArgumentNullException.ThrowIfNull(resolution);
        var day = IsoDate(resolution.SupplyDate);
        var reasonCode = resolution.VatexCode is null ? null : new XElement(Cbc + "TaxExemptionReasonCode", resolution.VatexCode);

        // EN 16931 (BR-S-10) forbids an exemption reason on the standard rate.
        var standard = string.Equals(resolution.Uncl5305CategoryCode, "S", StringComparison.Ordinal);
        var reason = resolution.LegalReference is null || standard ? null : new XElement(Cbc + "TaxExemptionReason", resolution.LegalReference);
        var scheme = new XElement(Cac + "TaxScheme", new XElement(Cbc + "ID", "VAT"));
        var category = new XElement(
            Cac + "TaxCategory",
            new XElement(Cbc + "ID", resolution.Uncl5305CategoryCode),
            new XElement(Cbc + "Percent", Number(resolution.RatePercentage)),
            reasonCode,
            reason,
            scheme);

        var root = new XElement(
            Invoice + "Invoice",
            new XAttribute(XNamespace.Xmlns + "cac", Cac.NamespaceName),
            new XAttribute(XNamespace.Xmlns + "cbc", Cbc.NamespaceName),
            new XElement(Cbc + "CustomizationID", CustomizationId),
            new XElement(Cbc + "ProfileID", ProfileId),
            new XElement(Cbc + "ID", number),
            new XElement(Cbc + "IssueDate", IsoDate(issueDate)),
            new XElement(Cbc + "InvoiceTypeCode", "380"),
            new XElement(Cbc + "DocumentCurrencyCode", currency),
            new XElement(Cac + "InvoicePeriod", new XElement(Cbc + "StartDate", day), new XElement(Cbc + "EndDate", day)),
            new XElement(
                Cac + "TaxTotal",
                Amount("TaxAmount", resolution.TaxAmount, currency),
                new XElement(
                    Cac + "TaxSubtotal",
                    Amount("TaxableAmount", resolution.NetAmount, currency),
                    Amount("TaxAmount", resolution.TaxAmount, currency),
                    category)),
            new XElement(
                Cac + "LegalMonetaryTotal",
                Amount("LineExtensionAmount", resolution.NetAmount, currency),
                Amount("TaxExclusiveAmount", resolution.NetAmount, currency),
                Amount("TaxInclusiveAmount", resolution.GrossAmount, currency),
                Amount("PayableAmount", resolution.GrossAmount, currency)));

        var settings = new XmlWriterSettings { Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), Indent = true, NewLineChars = "\n" };
        using var stream = new MemoryStream();
        using (var writer = XmlWriter.Create(stream, settings))
        {
            new XDocument(root).Save(writer);
        }

        var bytes = stream.ToArray();
        return new PeppolXmlDto
        {
            Xml = Encoding.UTF8.GetString(bytes),
            Sha256Hash = Convert.ToHexStringLower(SHA256.HashData(bytes)),
            ProfileId = ProfileId,
        };
    }

    private static XElement Amount(string name, decimal value, string currency) =>
        new(Cbc + name, new XAttribute("currencyID", currency), Number(value));

    private static string Number(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static string IsoDate(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
