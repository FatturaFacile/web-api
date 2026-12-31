// <copyright file="KpiComparisonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>An indicator in the period compared with.</summary>
/// <param name="Period">The period.</param>
/// <param name="Value">The value.</param>
/// <param name="Details">The details.</param>
public sealed record KpiComparisonDto(PeriodDto Period, string? Value, IReadOnlyDictionary<string, object?>? Details);
