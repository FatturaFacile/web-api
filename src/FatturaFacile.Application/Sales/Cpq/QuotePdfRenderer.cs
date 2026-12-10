// <copyright file="QuotePdfRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Renders a quote as a PDF in the language of the customer (Laravel "DocumentPdfService" for quotes). The text of the labels
/// comes from the backend translations ("sales.cpq_pdf.*"); when a signed link is given the PDF ends with its audit certificate.
/// </summary>
/// <param name="translator">The translator.</param>
/// <param name="contacts">The contacts.</param>
public sealed class QuotePdfRenderer(ITranslator translator, IRepository<Contact> contacts)
{
    /// <summary>
    /// The group of the labels.
    /// </summary>
    public const string LabelGroup = "sales.cpq_pdf";

    private const int DescriptionWidth = 40;

    private static readonly Dictionary<string, string> English = new(StringComparer.Ordinal)
    {
        ["title"] = "Quote",
        ["date"] = "Date",
        ["valid_until"] = "Valid until",
        ["customer"] = "Customer",
        ["currency"] = "Currency",
        ["lines"] = "Lines",
        ["optional"] = "optional",
        ["not_selected"] = "not selected",
        ["subtotal"] = "Subtotal",
        ["discount"] = "Discount",
        ["total_net"] = "Net total",
        ["total_tax"] = "Tax",
        ["total_gross"] = "Total",
        ["notes"] = "Notes",
        ["specifications"] = "Specifications",
        ["certificate"] = "Signature certificate",
        ["signer"] = "Signed by",
        ["signer_role"] = "Role",
        ["signed_at"] = "Signed at",
        ["ip_address"] = "IP address",
        ["purchase_order"] = "Purchase order",
        ["payload_hash"] = "Payload SHA-256",
    };

    /// <summary>
    /// Renders a quote.
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <param name="items">The lines of the quote.</param>
    /// <param name="locale">The two-letter language.</param>
    /// <param name="showTechnicalDetails">Whether the specifications of the configured lines are printed.</param>
    /// <param name="signature">The signed link whose audit certificate is printed, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    public Task<QuotePdfFile> RenderAsync(Quote quote, IReadOnlyList<QuoteItem> items, string locale, bool showTechnicalDetails, QuoteSignatureRequest? signature, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(items);
        return RenderCoreAsync(quote, items, locale, showTechnicalDetails, signature, cancellationToken);
    }

    private static string Money(decimal amount) => amount.ToString("#,##0.00", CultureInfo.InvariantCulture);

    private static string Clip(string text) => text.Length > DescriptionWidth ? text[..DescriptionWidth] : text;

    private static string FlagOf(QuoteItem item, string optional, string notSelected) => (item.IsOptional, item.IsSelected) switch
    {
        (false, _) => string.Empty,
        (true, true) => $" ({optional})",
        (true, false) => $" ({optional}, {notSelected})",
    };

    private static string Day(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static IEnumerable<string> Specs(QuoteItem item) =>
        ConfigurationSnapshots.Parse(item.ConfigurationSnapshot) is { ValueKind: JsonValueKind.Object } root
        && root.TryGetProperty("labels", out var labels)
            ? LabelLines(JsonNode.Parse(labels.GetRawText()))
            : [];

    private static List<string> LabelLines(JsonNode? labels) => labels switch
    {
        JsonArray array => [.. array.Select(label => label?.ToString() ?? string.Empty)],
        JsonObject map => [.. map.Select(pair => $"{pair.Key}: {pair.Value}")],
        _ => [],
    };

    private async Task<string> LabelAsync(string key, string locale, CancellationToken cancellationToken)
    {
        var text = await translator.TranslateAsync($"{LabelGroup}.{key}", CpqLocales.ToLocaleCode(locale), parameters: null, cancellationToken).ConfigureAwait(false);
        return text ?? English[key];
    }

    private async Task<QuotePdfFile> RenderCoreAsync(Quote quote, IReadOnlyList<QuoteItem> items, string locale, bool showTechnicalDetails, QuoteSignatureRequest? signature, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(quote.ContactId, cancellationToken).ConfigureAwait(false);
        var lines = new List<string>
        {
            $"{await LabelAsync("date", locale, cancellationToken).ConfigureAwait(false)}: {Day(quote.Date)}",
        };
        if (quote.ValidUntil is { } validUntil)
        {
            lines.Add($"{await LabelAsync("valid_until", locale, cancellationToken).ConfigureAwait(false)}: {Day(validUntil)}");
        }

        lines.Add($"{await LabelAsync("customer", locale, cancellationToken).ConfigureAwait(false)}: {contact?.DisplayName}");
        lines.Add($"{await LabelAsync("currency", locale, cancellationToken).ConfigureAwait(false)}: {quote.Currency}");
        lines.Add(string.Empty);
        lines.Add(await LabelAsync("lines", locale, cancellationToken).ConfigureAwait(false));
        var optional = await LabelAsync("optional", locale, cancellationToken).ConfigureAwait(false);
        var notSelected = await LabelAsync("not_selected", locale, cancellationToken).ConfigureAwait(false);
        var specifications = await LabelAsync("specifications", locale, cancellationToken).ConfigureAwait(false);
        foreach (var item in items)
        {
            var flag = FlagOf(item, optional, notSelected);
            lines.Add(string.Create(
                CultureInfo.InvariantCulture,
                $"{item.Position + 1}. {Clip(item.Description)}{flag}  {item.Quantity:0.####} x {Money(item.UnitPrice)}  -{item.DiscountPercentage:0.##}%  {Money(item.LineTotal)}"));
            if (showTechnicalDetails)
            {
                lines.AddRange(Specs(item).Select(spec => $"    {specifications}: {spec}"));
            }
        }

        lines.Add(string.Empty);
        lines.Add($"{await LabelAsync("subtotal", locale, cancellationToken).ConfigureAwait(false)}: {Money(quote.Subtotal)}");
        lines.Add($"{await LabelAsync("discount", locale, cancellationToken).ConfigureAwait(false)}: {Money(quote.DiscountAmount)}");
        lines.Add($"{await LabelAsync("total_net", locale, cancellationToken).ConfigureAwait(false)}: {Money(quote.TotalNet)}");
        lines.Add($"{await LabelAsync("total_tax", locale, cancellationToken).ConfigureAwait(false)}: {Money(quote.TotalTax)}");
        lines.Add($"{await LabelAsync("total_gross", locale, cancellationToken).ConfigureAwait(false)}: {Money(quote.TotalGross)} {quote.Currency}");
        if (!string.IsNullOrWhiteSpace(quote.Notes))
        {
            lines.Add(string.Empty);
            lines.Add($"{await LabelAsync("notes", locale, cancellationToken).ConfigureAwait(false)}: {quote.Notes}");
        }

        if (signature is { SignedAt: { } signedAt })
        {
            lines.AddRange(await CertificateAsync(signature, signedAt, locale, cancellationToken).ConfigureAwait(false));
        }

        var title = $"{await LabelAsync("title", locale, cancellationToken).ConfigureAwait(false)} {quote.QuoteNumber}";
        return new QuotePdfFile(SimplePdfWriter.Write(title, lines), $"quote-{quote.QuoteNumber}.pdf");
    }

    private async Task<List<string>> CertificateAsync(QuoteSignatureRequest signature, DateTime signedAt, string locale, CancellationToken cancellationToken)
    {
        var lines = new List<string>
        {
            string.Empty,
            await LabelAsync("certificate", locale, cancellationToken).ConfigureAwait(false),
            $"{await LabelAsync("signer", locale, cancellationToken).ConfigureAwait(false)}: {signature.SignerName}",
            $"{await LabelAsync("signer_role", locale, cancellationToken).ConfigureAwait(false)}: {signature.SignerRole}",
            $"{await LabelAsync("signed_at", locale, cancellationToken).ConfigureAwait(false)}: {signedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)} UTC",
            $"{await LabelAsync("ip_address", locale, cancellationToken).ConfigureAwait(false)}: {signature.IpAddress}",
        };
        if (!string.IsNullOrWhiteSpace(signature.PurchaseOrderNumber))
        {
            lines.Add($"{await LabelAsync("purchase_order", locale, cancellationToken).ConfigureAwait(false)}: {signature.PurchaseOrderNumber}");
        }

        lines.Add($"{await LabelAsync("payload_hash", locale, cancellationToken).ConfigureAwait(false)}: {signature.PayloadHash}");
        return lines;
    }
}
