// <copyright file="CopqKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Quality.Analytics;

/// <summary>The quality indicators of a period.</summary>
/// <param name="TotalCopq">The total cost of poor quality.</param>
/// <param name="OpenNcrs">The NCRs not closed, whatever the period.</param>
/// <param name="Active8d">The 8D investigations not concluded, whatever the period.</param>
/// <param name="FirstPassYieldPct">The share of inspections passed without concession.</param>
/// <param name="InspectionsCompleted">The completed inspections.</param>
/// <param name="QuarantineStockValue">The value of the goods NCRs hold in quarantine.</param>
public sealed record CopqKpisDto(decimal TotalCopq, int OpenNcrs, [property: JsonPropertyName("active_8d")] int Active8d, decimal? FirstPassYieldPct, int InspectionsCompleted, decimal QuarantineStockValue);
