// <copyright file="DashboardDataDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// The data of the widgets of the dashboard.
/// </summary>
/// <param name="Widgets">The widgets.</param>
/// <param name="GeneratedAt">When the data was calculated.</param>
public sealed record DashboardDataDto(IReadOnlyList<WidgetDataDto> Widgets, DateTime GeneratedAt);
