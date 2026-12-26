// <copyright file="KpiWidgetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>A computed widget.</summary>
/// <param name="WidgetId">The identifier.</param>
/// <param name="KpiCode">The indicator.</param>
/// <param name="RoleCode">The role of the indicator.</param>
/// <param name="WidgetType">The visualisation.</param>
/// <param name="SortOrder">The order.</param>
/// <param name="Position">The place on the grid.</param>
/// <param name="DrillDownRouteTemplate">The drill-down route.</param>
/// <param name="SourceDocumentType">The documents behind it.</param>
/// <param name="Value">The figure.</param>
/// <param name="Comparison">The comparison.</param>
/// <param name="FxApplied">The rate applied to money.</param>
/// <param name="Alerts">The breaches raised now.</param>
/// <param name="Data">The indicator specific data.</param>
public sealed record KpiWidgetDto(Guid WidgetId, string KpiCode, string RoleCode, string WidgetType, int SortOrder, KpiPositionDto Position, string DrillDownRouteTemplate, string SourceDocumentType, decimal? Value, KpiComparisonDto Comparison, KpiFxAppliedDto? FxApplied, IReadOnlyList<KpiWidgetAlertDto> Alerts, IReadOnlyDictionary<string, object?> Data);
