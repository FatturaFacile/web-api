// <copyright file="PublicQuoteSignaturePageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The page the customer opens from a signature link.
/// </summary>
/// <param name="Locale">The language of the link.</param>
/// <param name="ExpiresAt">The instant the link expires.</param>
/// <param name="Quote">The quote to review.</param>
public sealed record PublicQuoteSignaturePageDto(string Locale, DateTime ExpiresAt, PublicQuoteDto Quote);
