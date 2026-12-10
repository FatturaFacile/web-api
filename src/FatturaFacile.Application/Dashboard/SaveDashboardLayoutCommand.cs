// <copyright file="SaveDashboardLayoutCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// Saves the dashboard layout of the current user.
/// </summary>
public sealed record SaveDashboardLayoutCommand : ICommand<DashboardLayoutDto>, ITransactionalRequest
{
    /// <summary>Gets the name; the saved name (or the default one) when not sent.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the placements of the widgets; required.</summary>
    public Optional<IReadOnlyList<WidgetPlacementInput>?> WidgetsLayout { get; init; }
}
