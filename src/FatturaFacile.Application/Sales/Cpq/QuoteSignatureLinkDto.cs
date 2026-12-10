// <copyright file="QuoteSignatureLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// A newly created signature link: the token is shown once and only its hash is stored.
/// </summary>
/// <param name="Request">The link.</param>
/// <param name="Token">The 256-bit token in hexadecimal.</param>
public sealed record QuoteSignatureLinkDto(QuoteSignatureRequestDto Request, string Token)
{
    /// <summary>
    /// Gets the path of the customer page, relative to the front end.
    /// </summary>
    public string Path => "/quote-signature/" + Token;

    /// <summary>
    /// Gets the full address of the customer page, set by the host that knows the address of the front end.
    /// </summary>
    public string Url { get; init; } = string.Empty;
}
