// <copyright file="BiQueryOutcomeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The outcome of a query: its rows and, when a layout was asked for, the pivot table.</summary>
/// <param name="Result">The rows.</param>
/// <param name="Pivot">The pivot table.</param>
public sealed record BiQueryOutcomeDto(BiQueryResultDto Result, BiPivotResultDto? Pivot);
