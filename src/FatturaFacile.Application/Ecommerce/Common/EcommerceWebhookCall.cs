// <copyright file="EcommerceWebhookCall.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// A webhook delivery as the shop sent it: the raw body (which the signature covers) and the headers.
/// </summary>
public sealed class EcommerceWebhookCall
{
    private readonly Dictionary<string, string> _headers;

    /// <summary>
    /// Initializes a new instance of the <see cref="EcommerceWebhookCall"/> class.
    /// </summary>
    /// <param name="body">The raw body.</param>
    /// <param name="headers">The headers; names are case insensitive.</param>
    public EcommerceWebhookCall(ReadOnlyMemory<byte> body, IReadOnlyDictionary<string, string> headers)
    {
        ArgumentNullException.ThrowIfNull(headers);
        Body = body;
        _headers = new Dictionary<string, string>(headers, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>Gets the raw body.</summary>
    public ReadOnlyMemory<byte> Body { get; }

    /// <summary>Gets a header.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The value, or null when the header is missing or empty.</returns>
    public string? Header(string name) =>
        _headers.TryGetValue(name, out var value) && value.Length > 0 ? value : null;
}
