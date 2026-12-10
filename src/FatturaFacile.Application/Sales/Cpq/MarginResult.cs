// <copyright file="MarginResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The margin of the lines of a quote and of the quote.
/// </summary>
/// <param name="Lines">The figures of every line.</param>
/// <param name="Totals">The figures of the quote.</param>
public sealed record MarginResult(IReadOnlyList<MarginLineResult> Lines, MarginTotals Totals);
