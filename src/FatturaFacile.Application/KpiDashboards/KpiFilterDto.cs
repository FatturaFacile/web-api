// <copyright file="KpiFilterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The filter a cockpit was computed with.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="Comparison">The comparison.</param>
/// <param name="CompanyIds">The legal entities.</param>
/// <param name="CostCenterIds">The cost centers.</param>
/// <param name="DisplayCurrency">The display currency.</param>
/// <param name="IncludeIntercompanyEliminations">Whether intercompany amounts are eliminated.</param>
public sealed record KpiFilterDto(DateOnly From, DateOnly To, string Comparison, IReadOnlyList<Guid> CompanyIds, IReadOnlyList<Guid> CostCenterIds, string DisplayCurrency, bool IncludeIntercompanyEliminations);
