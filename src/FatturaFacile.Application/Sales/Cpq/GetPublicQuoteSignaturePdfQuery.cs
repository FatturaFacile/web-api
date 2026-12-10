// <copyright file="GetPublicQuoteSignaturePdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Renders the quote behind a signature link as a PDF. Public: the token is the credential.
/// </summary>
/// <param name="Token">The token of the link.</param>
/// <param name="Locale">The two-letter language chosen by the customer; the language of the link when absent or unknown.</param>
public sealed record GetPublicQuoteSignaturePdfQuery(string? Token, string? Locale) : IQuery<QuotePdfFile>;
