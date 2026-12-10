// <copyright file="GetCpqQuoteQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// Gets a quote revision with its sections, lines, audit events, signature envelopes and comments ("GET /api/v1/cpq/quotes/{id}").
/// </summary>
/// <param name="Id">The revision.</param>
public sealed record GetCpqQuoteQuery(Guid Id) : IQuery<CpqQuoteDto>;
