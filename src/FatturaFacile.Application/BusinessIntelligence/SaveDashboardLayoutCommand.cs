// <copyright file="SaveDashboardLayoutCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Moves and resizes several widgets of a dashboard at once, so that widgets can swap places.</summary>
/// <param name="Id">The dashboard.</param>
/// <param name="Layout">The new rectangles.</param>
public sealed record SaveDashboardLayoutCommand(Guid Id, IReadOnlyList<WidgetPlacement>? Layout)
    : ICommand<DashboardDto>, ITransactionalRequest;
