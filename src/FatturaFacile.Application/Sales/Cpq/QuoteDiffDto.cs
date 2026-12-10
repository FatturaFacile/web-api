// <copyright file="QuoteDiffDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The comparison of two revisions of a quote: lines added, removed and modified and the effect on totals and margin.
/// </summary>
/// <param name="From">The first revision.</param>
/// <param name="To">The second revision.</param>
/// <param name="Items">The lines that differ.</param>
/// <param name="Totals">The totals by name ("total_net", "total_tax", "total_gross", "cost_total", "margin_amount", "margin_percent").</param>
public sealed record QuoteDiffDto(QuoteDiffHeader From, QuoteDiffHeader To, QuoteDiffItems Items, IReadOnlyDictionary<string, QuoteDiffTotal> Totals);
