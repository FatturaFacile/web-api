// <copyright file="ReconciliationSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>How many pairs have each status.</summary>
/// <param name="Pairs">All the pairs.</param>
/// <param name="Matched">The matched ones.</param>
/// <param name="WithinTolerance">The ones within tolerance.</param>
/// <param name="InTransit">The ones explained by goods in transit.</param>
/// <param name="Variances">The unresolved ones.</param>
/// <param name="TotalVariance">The sum of what is not explained.</param>
public sealed record ReconciliationSummaryDto(int Pairs, int Matched, int WithinTolerance, int InTransit, int Variances, string TotalVariance);
