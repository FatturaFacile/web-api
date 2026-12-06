// <copyright file="PurchaseOrderReferenceExtractor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Reads the purchase order references an incoming supplier invoice carries: the FatturaPA "DatiOrdineAcquisto" block, the order
/// reference elements of a Swiss eBill XML and the free text of an OCR-read QR-bill.
/// </summary>
public static partial class PurchaseOrderReferenceExtractor
{
    private const string XmlSource = "xml";

    private const string EbillSource = "ebill";

    private const string OcrSource = "ocr";

    private static readonly string[] EbillOrderTags = ["PurchaseOrderReference", "BuyerOrderNumber", "CustomerOrderNumber", "OrderReference", "OrderNumber", "BuyerReference"];

    private static readonly Regex[] EbillOrderPatterns =
    [
        .. EbillOrderTags.Select(tag => new Regex("<(?:\\w+:)?" + tag + @">\s*(?<value>[^<]+?)\s*</", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, TimeSpan.FromSeconds(1))),
    ];

    [GeneratedRegex("<[^>]*>", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Tags { get; }

    [GeneratedRegex(@"<(?:\w+:)?DatiOrdineAcquisto>(?<block>.*?)</(?:\w+:)?DatiOrdineAcquisto>", RegexOptions.CultureInvariant | RegexOptions.Singleline | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex OrderBlocks { get; }

    [GeneratedRegex(@"<(?:\w+:)?IdDocumento>\s*(?<value>[^<]+?)\s*</", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex DocumentIds { get; }

    /// <summary>
    /// Lists the structured references, in the order they are found, without duplicates.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <returns>The references.</returns>
    public static IReadOnlyList<PurchaseOrderReference> Extract(PassiveInvoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        var xml = invoice.XmlPayload ?? string.Empty;
        if (xml.Length == 0)
        {
            return [];
        }

        var unique = new Dictionary<string, PurchaseOrderReference>(StringComparer.OrdinalIgnoreCase);
        foreach (var reference in FromXml(xml))
        {
            _ = unique.TryAdd(reference.Value, reference);
        }

        return [.. unique.Values];
    }

    /// <summary>
    /// Lists the texts of the invoice (XML and OCR payload) a number of a known order can be looked for in.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <returns>The searchable texts.</returns>
    public static IReadOnlyList<OrderReferenceHaystack> Haystacks(PassiveInvoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        var texts = new List<OrderReferenceHaystack>();
        var xml = invoice.XmlPayload ?? string.Empty;
        var ocr = invoice.QrRawPayload ?? string.Empty;
        if (xml.Length > 0)
        {
            texts.Add(new OrderReferenceHaystack(OrderReferenceText.Normalize(Tags.Replace(xml, string.Empty)), IsFatturaPa(xml) ? XmlSource : EbillSource));
        }

        if (ocr.Length > 0)
        {
            texts.Add(new OrderReferenceHaystack(OrderReferenceText.Normalize(ocr), OcrSource));
        }

        return texts;
    }

    private static bool IsFatturaPa(string xml) => xml.Contains("FatturaElettronica", StringComparison.OrdinalIgnoreCase);

    private static List<PurchaseOrderReference> FromXml(string xml)
    {
        var found = new List<PurchaseOrderReference>();
        if (IsFatturaPa(xml))
        {
            foreach (Match block in OrderBlocks.Matches(xml))
            {
                var id = DocumentIds.Match(block.Groups["block"].Value);
                if (id.Success)
                {
                    found.Add(new PurchaseOrderReference(WebUtility.HtmlDecode(id.Groups["value"].Value).Trim(), XmlSource));
                }
            }

            return found;
        }

        foreach (var pattern in EbillOrderPatterns)
        {
            found.AddRange(pattern.Matches(xml).Select(match => new PurchaseOrderReference(WebUtility.HtmlDecode(match.Groups["value"].Value).Trim(), EbillSource)));
        }

        return found;
    }
}
