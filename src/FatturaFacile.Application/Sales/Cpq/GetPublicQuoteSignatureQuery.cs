// <copyright file="GetPublicQuoteSignatureQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Opens the quote behind a signature link, in the language of the link and without cost or margin. Public: the token is the credential.
/// </summary>
/// <param name="Token">The token of the link.</param>
public sealed record GetPublicQuoteSignatureQuery(string? Token) : IQuery<PublicQuoteSignaturePageDto>;
