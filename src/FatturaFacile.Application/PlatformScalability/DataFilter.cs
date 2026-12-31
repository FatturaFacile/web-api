// <copyright file="DataFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>The row filters of a dataset read.</summary>
/// <param name="Search">The free text.</param>
/// <param name="Filter">The equality filters by column.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record DataFilter(string? Search, IReadOnlyDictionary<string, string>? Filter, DateOnly? From, DateOnly? To);
