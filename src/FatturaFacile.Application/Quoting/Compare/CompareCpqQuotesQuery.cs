// <copyright file="CompareCpqQuotesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Compare;

/// <summary>
/// Compares two revisions of the same quote ("GET /api/v1/cpq/quotes/{id}/compare/{otherId}").
/// </summary>
/// <param name="Id">The first revision.</param>
/// <param name="OtherId">The second revision.</param>
public sealed record CompareCpqQuotesQuery(Guid Id, Guid OtherId) : IQuery<CpqComparisonDto>;
