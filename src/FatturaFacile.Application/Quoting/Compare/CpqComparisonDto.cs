// <copyright file="CpqComparisonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Compare;

/// <summary>
/// The structural difference of two revisions of the same quote.
/// </summary>
/// <param name="From">The number of the first revision.</param>
/// <param name="To">The number of the second revision.</param>
/// <param name="Sections">The difference of the sections.</param>
/// <param name="Lines">The difference of the lines.</param>
/// <param name="Totals">The difference of the net, tax, gross and margin totals.</param>
public sealed record CpqComparisonDto(string From, string To, CpqDiffSetDto Sections, CpqDiffSetDto Lines, IReadOnlyDictionary<string, CpqTotalDiffDto> Totals);
