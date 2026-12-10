// <copyright file="DashboardLayoutDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Dashboard.Widgets;

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// The dashboard layout of the current user.
/// </summary>
/// <param name="Id">The saved layout, or null for the factory layout.</param>
/// <param name="Name">The name.</param>
/// <param name="IsDefault">Whether the layout is the default one of the user.</param>
/// <param name="IsCustomized">Whether the user saved the layout.</param>
/// <param name="WidgetsLayout">The placements of the widgets.</param>
/// <param name="UpdatedAt">When the layout was saved.</param>
public sealed record DashboardLayoutDto(
    Guid? Id,
    string Name,
    bool IsDefault,
    bool IsCustomized,
    IReadOnlyList<WidgetPlacementDto> WidgetsLayout,
    DateTime? UpdatedAt);
