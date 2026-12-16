// <copyright file="GetMarginSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>Totals the margin waterfall of a period.</summary>
/// <param name="Filter">The query string.</param>
public sealed record GetMarginSummaryQuery(MarginFilter Filter) : IQuery<MarginSummaryDto>;
