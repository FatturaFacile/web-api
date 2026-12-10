// <copyright file="GetCpqQuoteDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Documents;

/// <summary>
/// Gets the signed proposal ("proposal") or the audit certificate ("certificate") of a quote ("GET /api/v1/cpq/quotes/{id}/documents/{kind}").
/// </summary>
/// <param name="Id">The revision.</param>
/// <param name="Kind">The document kind.</param>
public sealed record GetCpqQuoteDocumentQuery(Guid Id, string Kind) : IQuery<CpqDocumentFile>;
