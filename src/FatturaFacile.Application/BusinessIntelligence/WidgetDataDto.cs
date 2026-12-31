// <copyright file="WidgetDataDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The figures of a widget, or why it cannot be drawn.</summary>
/// <param name="WidgetId">The widget.</param>
/// <param name="Status">"ok" or "error".</param>
/// <param name="Error">Why it cannot be drawn.</param>
/// <param name="Result">The flat result.</param>
/// <param name="Pivot">The pivot, when the widget lays one out.</param>
/// <param name="Drill">The drill position, when the widget has a drill path.</param>
public sealed record WidgetDataDto(
    Guid WidgetId,
    string Status,
    string? Error,
    BiQueryResultDto? Result,
    BiPivotResultDto? Pivot,
    WidgetDrillDto? Drill);
