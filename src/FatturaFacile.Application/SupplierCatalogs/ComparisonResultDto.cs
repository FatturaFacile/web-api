// <copyright file="ComparisonResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The outcome of a price comparison.</summary>
/// <param name="Lines">The lines.</param>
/// <param name="Strategies">The strategies.</param>
/// <param name="Unmatched">The unmatched.</param>
/// <param name="BaseCurrency">The base currency.</param>
/// <param name="Warnings">The warnings.</param>
public sealed record ComparisonResultDto(
    IReadOnlyList<ComparisonLineDto> Lines,
    IReadOnlyDictionary<string, ComparisonStrategyDto> Strategies,
    IReadOnlyList<string> Unmatched,
    string BaseCurrency,
    IReadOnlyList<string> Warnings);
