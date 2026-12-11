// <copyright file="GetPublicQuoteDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quoting.Documents;

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// Downloads the signed proposal or the audit certificate of an accepted proposal from its public link.
/// </summary>
/// <param name="Token">The token of the link.</param>
/// <param name="Session">The session opened with the PIN, if any.</param>
/// <param name="Kind">The document: "proposal" or "certificate".</param>
public sealed record GetPublicQuoteDocumentQuery(string? Token, string? Session, string Kind) : IQuery<CpqDocumentFile>;
