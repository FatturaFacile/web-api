// <copyright file="KpiComparisonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>A value against its reference.</summary>
/// <param name="Mode">The comparison.</param>
/// <param name="PriorValue">The reference value.</param>
/// <param name="Delta">The difference.</param>
/// <param name="DeltaPercent">The difference in percent.</param>
public sealed record KpiComparisonDto(string Mode, decimal? PriorValue, decimal? Delta, decimal? DeltaPercent);
