// <copyright file="QuotePayloadHasher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The SHA-256 of the canonical payload of a quote (Laravel "QuoteSignatureService::payloadHash"): header figures and lines in
/// a fixed order, so the same quote always gives the same hash and any later change gives another.
/// </summary>
public static class QuotePayloadHasher
{
    private static readonly JsonSerializerOptions Options = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>
    /// Computes the hash.
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <param name="items">The lines of the quote.</param>
    /// <returns>The SHA-256 in lowercase hexadecimal.</returns>
    public static string Hash(Quote quote, IEnumerable<QuoteItem> items)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(items);
        var payload = new Payload(
            quote.QuoteNumber,
            quote.ContactId,
            quote.Currency,
            Day(quote.Date),
            quote.ValidUntil is { } validUntil ? Day(validUntil) : null,
            Fixed(quote.TotalNet, 2),
            Fixed(quote.TotalTax, 2),
            Fixed(quote.TotalGross, 2),
            [.. items.OrderBy(i => i.Id.ToString(), StringComparer.Ordinal).Select(PayloadItem.From)]);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload, Options))));
    }

    private static string Day(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string Fixed(decimal value, int decimals) => value.ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

    private sealed record Payload(string QuoteNumber, Guid ContactId, string Currency, string Date, string? ValidUntil, string TotalNet, string TotalTax, string TotalGross, IReadOnlyList<PayloadItem> Items);

    private sealed record PayloadItem(Guid? ProductId, string Description, string Quantity, string UnitPrice, string TaxRate, string DiscountPercentage, string LineTotal, bool IsOptional, bool IsSelected)
    {
        public static PayloadItem From(QuoteItem item) => new(
            item.ProductId,
            item.Description,
            Fixed(item.Quantity, 4),
            Fixed(item.UnitPrice, 4),
            Fixed(item.TaxRate, 2),
            Fixed(item.DiscountPercentage, 2),
            Fixed(item.LineTotal, 2),
            item.IsOptional,
            item.IsSelected);
    }
}
