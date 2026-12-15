// <copyright file="ReturnFileParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.CollectionRemittances;

namespace FatturaFacile.Application.CollectionRemittances.Files;

/// <summary>Reads the return files of the bank: CBI, LSV+, camt.054 and pain.002.</summary>
public static class ReturnFileParser
{
    /// <summary>Reads a file.</summary>
    /// <param name="format">The format (cbi, lsv, camt054, pain002).</param>
    /// <param name="content">The file.</param>
    /// <returns>The returns.</returns>
    public static IReadOnlyList<ParsedReturn> Parse(string format, string content) => format switch
    {
        "cbi" => CbiRiBaFile.ParseReturns(content),
        "lsv" => LsvBddFile.ParseReturns(content),
        _ => Iso(content),
    };

    private static IReadOnlyList<ParsedReturn> Iso(string content)
    {
        ArgumentNullException.ThrowIfNull(content);
        XDocument document;
        try
        {
            using var text = new StringReader(content.TrimStart((char)0xFEFF));
            using var reader = XmlReader.Create(text, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
            document = XDocument.Load(reader);
        }
        catch (XmlException)
        {
            throw CollectionErrors.InvalidReturnFile();
        }

        var all = document.Descendants().ToList();
        var isStatus = all.Exists(e => Is(e, "CstmrPmtStsRpt"));
        if (!isStatus && !all.Exists(e => Is(e, "BkToCstmrDbtCdtNtfctn")))
        {
            throw CollectionErrors.InvalidReturnFile();
        }

        var returns = isStatus ? StatusReport(all) : Notification(all);
        return [.. returns.Where(r => r.EndToEndId.Length > 0)];
    }

    private static IEnumerable<ParsedReturn> StatusReport(IEnumerable<XElement> all) => all
        .Where(e => Is(e, "TxInfAndSts") && string.Equals(Text(Child(e, "TxSts")), "RJCT", StringComparison.Ordinal))
        .Select(t => new ParsedReturn(Text(Child(t, "OrgnlEndToEndId")) ?? string.Empty, ReturnReasonCatalog.ToIso(Text(Path(t, "StsRsnInf", "Rsn", "Cd")) ?? "NARR", "ISO"))
        {
            RTransaction = "REJECT",
            MandateReference = Text(Deep(t, "MndtId")),
            Amount = Money(Text(Deep(t, "InstdAmt"))),
            ReturnDate = Day(Text(Deep(t, "ReqdColltnDt"))),
        });

    private static IEnumerable<ParsedReturn> Notification(IEnumerable<XElement> all)
    {
        foreach (var entry in all.Where(e => Is(e, "Ntry")))
        {
            var family = Text(Path(entry, "BkTxCd", "Domn", "Fmly", "SubFmlyCd"));
            var reversal = string.Equals(Text(Child(entry, "RvslInd")), "true", StringComparison.OrdinalIgnoreCase);
            var booked = Text(Path(entry, "BookgDt", "Dt"));
            foreach (var detail in entry.Descendants().Where(e => Is(e, "TxDtls")))
            {
                var reason = Text(Path(Deep(detail, "RtrInf"), "Rsn", "Cd"));

                // A successful collection has no return information, no reversal flag and no unpaid sub-family.
                if (reason is null && !reversal && family is not ("UPDD" or "PRDD" or "RRTN" or "RDDR"))
                {
                    continue;
                }

                var code = ReturnReasonCatalog.ToIso(reason ?? "NARR", "ISO");
                var charges = Deep(detail, "Chrgs");
                yield return new ParsedReturn(Text(Deep(detail, "EndToEndId")) ?? string.Empty, code)
                {
                    RTransaction = ReturnReasonCatalog.RTransactionFor(code, reversal || string.Equals(family, "PRDD", StringComparison.Ordinal) ? "REVERSAL" : null),
                    MandateReference = Text(Deep(detail, "MndtId")),
                    Amount = Money(Text(Path(Deep(detail, "AmtDtls"), "TxAmt", "Amt")) ?? Text(Child(detail, "Amt")) ?? Text(Child(entry, "Amt"))),
                    ReturnDate = Day(Text(Deep(detail, "IntrBkSttlmDt")) ?? booked),
                    BankCharges = Money(Text(Deep(charges, "TtlChrgsAndTaxAmt")) ?? Text(Deep(charges, "Amt"))) ?? 0m,
                };
            }
        }
    }

    private static bool Is(XElement element, string name) => string.Equals(element.Name.LocalName, name, StringComparison.Ordinal);

    private static XElement? Child(XElement? element, string name) => element?.Elements().FirstOrDefault(e => Is(e, name));

    private static XElement? Deep(XElement? element, string name) => element?.Descendants().FirstOrDefault(e => Is(e, name));

    private static XElement? Path(XElement? element, params string[] names) => names.Aggregate(element, Child);

    private static string? Text(XElement? element) => string.IsNullOrWhiteSpace(element?.Value) ? null : element.Value.Trim();

    private static decimal? Money(string? value) =>
        decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount) ? Math.Round(amount, 2, MidpointRounding.AwayFromZero) : null;

    private static DateOnly? Day(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;
}
