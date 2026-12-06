// <copyright file="CamtCreditParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Sales.PaymentImports;

/// <summary>
/// Reads the credits (incoming payments) of an ISO 20022 camt.053 or camt.054 document (Laravel "CamtParser"). Debits and
/// reversals are ignored; one credit is produced per transaction detail of an entry. The document is read without DTD
/// processing or external resolution.
/// </summary>
public static class CamtCreditParser
{
    /// <summary>
    /// The code of a document that is not a camt statement.
    /// </summary>
    public const string InvalidFileCode = "invalid_camt_file";

    private const string DefaultCurrency = "CHF";
    private const string Credit = "CRDT";
    private const int EntryReferenceMaxLength = 100;
    private const int RemittanceMaxLength = 500;

    /// <summary>
    /// Parses a camt.053 or camt.054 document.
    /// </summary>
    /// <param name="xml">The XML text.</param>
    /// <returns>The credits, in the order of the document.</returns>
    /// <exception cref="BusinessRuleViolationException">The text is not an XML document with at least one entry.</exception>
    public static IReadOnlyList<CamtCredit> Parse(string xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        var document = Load(xml);
        var entries = document.Descendants().Where(e => string.Equals(e.Name.LocalName, "Ntry", StringComparison.Ordinal)).ToList();
        if (entries.Count == 0)
        {
            throw Invalid();
        }

        var credits = new List<CamtCredit>();
        foreach (var entry in entries)
        {
            if (!string.Equals(Text(entry, "CdtDbtInd"), Credit, StringComparison.Ordinal)
                || string.Equals(Text(entry, "RvslInd"), "true", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var date = BookingDate(entry);
            var details = Children(entry, "NtryDtls", "TxDtls");
            var split = details.Count > 1;
            for (var index = 0; index < Math.Max(details.Count, 1); index++)
            {
                credits.Add(ToCredit(entry, details.Count == 0 ? null : details[index], date, split, index));
            }
        }

        return credits;
    }

    private static BusinessRuleViolationException Invalid() =>
        new(InvalidFileCode, "The file is not a valid camt.053 or camt.054 statement.");

    private static XDocument Load(string xml)
    {
        using var text = new StringReader(xml);
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
        using var reader = XmlReader.Create(text, settings);
        try
        {
            return XDocument.Load(reader);
        }
        catch (XmlException)
        {
            throw Invalid();
        }
    }

    private static List<XElement> Children(XElement parent, params string[] path)
    {
        IEnumerable<XElement> current = [parent];
        foreach (var name in path)
        {
            current = current.SelectMany(e => e.Elements().Where(c => string.Equals(c.Name.LocalName, name, StringComparison.Ordinal)));
        }

        return [.. current];
    }

    private static XElement? First(XElement? parent, params string[] path) =>
        parent is null ? null : Children(parent, path).FirstOrDefault();

    private static string? Text(XElement? parent, params string[] path)
    {
        var value = First(parent, path)?.Value.Trim();
        return string.IsNullOrEmpty(value) ? null : value;
    }

    private static DateOnly? BookingDate(XElement entry)
    {
        var raw = Text(entry, "BookgDt", "Dt") ?? Truncate(Text(entry, "BookgDt", "DtTm"), 10) ?? Text(entry, "ValDt", "Dt");
        return DateOnly.TryParseExact(Truncate(raw, 10), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : null;
    }

    private static string? Truncate(string? value, int length) =>
        value is null || value.Length <= length ? value : value[..length];

    private static decimal Number(XElement? element) =>
        decimal.TryParse(element?.Value, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) ? value : 0m;

    private static decimal Cents(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static XElement? AmountOf(XElement entry, XElement? detail, bool split) =>
        detail is not null && split
            ? First(detail, "AmtDtls", "TxAmt", "Amt") ?? First(detail, "Amt") ?? First(entry, "Amt")
            : First(entry, "Amt");

    private static string HashOf(params string?[] parts) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join('|', parts.Select(part => part ?? string.Empty)))));

    private static CamtCredit ToCredit(XElement entry, XElement? detail, DateOnly? date, bool split, int index)
    {
        var amountElement = AmountOf(entry, detail, split);
        var reference = Text(detail, "RmtInf", "Strd", "CdtrRefInf", "Ref");
        var remittance = detail is null
            ? string.Empty
            : string.Join(' ', Children(detail, "RmtInf", "Ustrd").Select(e => e.Value.Trim()));
        var servicerReference = Text(detail, "Refs", "AcctSvcrRef") ?? Text(entry, "AcctSvcrRef") ?? string.Empty;
        var amount = Cents(Number(amountElement));
        var currency = amountElement?.Attribute("Ccy")?.Value ?? First(entry, "Amt")?.Attribute("Ccy")?.Value ?? DefaultCurrency;
        var hash = HashOf(
            servicerReference,
            Text(detail, "Refs", "EndToEndId"),
            reference,
            amount.ToString("0.##", CultureInfo.InvariantCulture),
            currency,
            date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            remittance,
            index.ToString(CultureInfo.InvariantCulture));
        return new CamtCredit(
            hash,
            date,
            amount,
            currency,
            servicerReference.Length > 0 ? Truncate(servicerReference, EntryReferenceMaxLength) : null,
            reference is null ? null : string.Concat(reference.Where(c => !char.IsWhiteSpace(c))),
            remittance.Length > 0 ? Truncate(remittance, RemittanceMaxLength) : null,
            Text(detail, "RltdPties", "Dbtr", "Nm") ?? Text(detail, "RltdPties", "Dbtr", "Pty", "Nm"),
            Fee(entry, detail, split),
            ReferenceType(detail, reference));
    }

    private static decimal Fee(XElement entry, XElement? detail, bool split)
    {
        var fromDetail = Charges(detail);
        return fromDetail > 0 || split ? fromDetail : Charges(entry);
    }

    private static decimal Charges(XElement? node)
    {
        if (node is null)
        {
            return 0m;
        }

        var total = First(node, "Chrgs", "TtlChrgsAndTaxAmt");
        return total is not null ? Cents(Number(total)) : Cents(Children(node, "Chrgs", "Rcrd", "Amt").Sum(Number));
    }

    private static string? ReferenceType(XElement? detail, string? reference)
    {
        if (reference is null)
        {
            return null;
        }

        var proprietary = (Text(detail, "RmtInf", "Strd", "CdtrRefInf", "Tp", "CdOrPrtry", "Prtry") ?? string.Empty).ToUpperInvariant();
        if (string.Equals(proprietary, "QRR", StringComparison.Ordinal))
        {
            return "qr";
        }

        if (proprietary.Contains("ISR", StringComparison.Ordinal))
        {
            return "pvr";
        }

        var code = (Text(detail, "RmtInf", "Strd", "CdtrRefInf", "Tp", "CdOrPrtry", "Cd") ?? string.Empty).ToUpperInvariant();
        var isCreditorReference = string.Equals(code, "SCOR", StringComparison.Ordinal) || reference.StartsWith("RF", StringComparison.OrdinalIgnoreCase);
        return isCreditorReference ? "scor" : "other";
    }
}
