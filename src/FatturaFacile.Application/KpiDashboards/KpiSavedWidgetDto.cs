// <copyright file="KpiSavedWidgetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>A widget of a saved layout.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="KpiCode">The indicator.</param>
/// <param name="WidgetType">The visualisation.</param>
/// <param name="DataSourceQueryName">The query feeding the widget.</param>
/// <param name="DefaultTimeComparison">The default comparison.</param>
/// <param name="ThresholdRules">The widget thresholds.</param>
/// <param name="DrillDownRouteTemplate">The drill-down route.</param>
/// <param name="SortOrder">The order.</param>
/// <param name="Position">The place on the grid.</param>
public sealed record KpiSavedWidgetDto(Guid Id, string KpiCode, string WidgetType, string DataSourceQueryName, string DefaultTimeComparison, JsonElement? ThresholdRules, string DrillDownRouteTemplate, int SortOrder, KpiPositionDto Position);
