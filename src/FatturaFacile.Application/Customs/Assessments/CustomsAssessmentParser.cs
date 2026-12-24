// <copyright file="CustomsAssessmentParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Application.Customs.Edec;
using FatturaFacile.Domain.Customs;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>
/// Reads a receiptRequestResponse of the edecReceipt schema v3.0 holding one assessment decision. A departure from the
/// schema is reported, not refused; the identity of the document and readable amounts are required, and a document type
/// declaration is refused.
/// </summary>
public static class CustomsAssessmentParser
{
    private const int MrnLength = 30;
    private const int NumberLength = 22;

    private static readonly XNamespace Ns = "http://www.e-dec.ch/xml/schema/edecReceiptResponse/v3";

    /// <summary>Takes the decision out of a signed SOAP message; other content is returned as it is.</summary>
    /// <param name="content">The uploaded file.</param>
    /// <returns>The decision and, when there was one, the envelope.</returns>
    public static CustomsRetrievedAssessment Open(ReadOnlyMemory<byte> content)
    {
        var root = Load(content).Root!;
        if (!string.Equals(root.Name.LocalName, "Envelope", StringComparison.Ordinal))
        {
            return new CustomsRetrievedAssessment(content);
        }

        var body = root.Elements().FirstOrDefault(e => string.Equals(e.Name.LocalName, "Body", StringComparison.Ordinal))
            ?.Elements().FirstOrDefault() ?? throw CustomsErrors.AssessmentUnreadable("The message has no body.");
        return new CustomsRetrievedAssessment(Encoding.UTF8.GetBytes(body.ToString(SaveOptions.DisableFormatting)), content);
    }

    /// <summary>Reads a decision.</summary>
    /// <param name="content">The XML.</param>
    /// <returns>The data.</returns>
    public static CustomsParsedAssessment Parse(ReadOnlyMemory<byte> content)
    {
        var document = Load(content);
        var node = (document.Root!.Name == Ns + "receiptRequestResponse" ? document.Root : null)
            ?.Elements()
            .FirstOrDefault(e => e.Name.Namespace == Ns && CustomsAssessmentDocumentTypes.All.Contains(e.Name.LocalName, StringComparer.Ordinal))
            ?? throw CustomsErrors.AssessmentUnreadable("The file holds no assessment decision.");

        var mrn = Read(node, "documentInformation", "documentNumber");
        var version = Read(node, "documentInformation", "documentVersion");
        var date = Read(node, "documentInformation", "documentDate");
        var number = Read(node, "traderDeclarationNumber");
        if (mrn.Length is 0 or > MrnLength
            || !int.TryParse(version, NumberStyles.None, CultureInfo.InvariantCulture, out var parsedVersion)
            || date.Length < 10
            || !DateOnly.TryParseExact(date[..10], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day)
            || number.Length > NumberLength)
        {
            throw CustomsErrors.AssessmentUnreadable("The decision lacks its number, version or date.");
        }

        return new CustomsParsedAssessment
        {
            DocumentType = node.Name.LocalName,
            Mrn = mrn,
            Version = parsedVersion,
            DocumentDate = day,
            TraderDeclarationNumber = number.Length == 0 ? null : number,
            DutyAmount = Amount(Read(node, "valuationSummary", "dutyAndAdditionalTaxes", "totalAmount")),
            VatAmount = Amount(Read(node, "valuationSummary", "VAT", "totalAmount")),
            AmountNotCharged = string.Equals(Read(node, "valuationSummary", "VAT", "amountNotCharged"), "1", StringComparison.Ordinal),
            VatByRate = VatByRate(node),
            SchemaErrors = EdecSchemaValidator.ReceiptErrors(document),
        };
    }

    private static XDocument Load(ReadOnlyMemory<byte> content)
    {
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
        try
        {
            using var stream = new MemoryStream(content.ToArray());
            using var reader = XmlReader.Create(stream, settings);
            return XDocument.Load(reader);
        }
        catch (XmlException)
        {
            throw CustomsErrors.AssessmentUnreadable("The file is not a valid XML message.");
        }
    }

    private static XElement? Find(XElement node, params string[] path)
    {
        var current = node;
        foreach (var name in path)
        {
            current = current?.Element(Ns + name);
        }

        return current;
    }

    private static string Read(XElement node, params string[] path) => Find(node, path)?.Value.Trim() ?? string.Empty;

    private static decimal Amount(string value)
    {
        if (value.Length == 0)
        {
            return 0m;
        }

        return decimal.TryParse(value, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var parsed)
            && Math.Abs(parsed) < 1_000_000_000_000m
            ? parsed
            : throw CustomsErrors.AssessmentUnreadable("An amount of the decision cannot be read.");
    }

    private static List<CustomsVatGroup> VatByRate(XElement decision) =>
    [
        .. decision.Elements(Ns + "goodsItem")
            .Select(item => Find(item, "valuationDetails"))
            .SelectMany(details => details?.Elements(Ns + "VAT") ?? [])
            .Select(vat => new CustomsVatGroup(Amount(Read(vat, "rate")), Amount(Read(vat, "basisForAssessment")), Amount(Read(vat, "amount"))))
            .GroupBy(g => g.Rate)
            .Select(g => new CustomsVatGroup(g.Key, g.Sum(x => x.Base), g.Sum(x => x.Amount))),
    ];
}
