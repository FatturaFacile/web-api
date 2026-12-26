// <copyright file="SaveKpiLayoutCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Saves the caller's own layout.</summary>
public sealed record SaveKpiLayoutCommand : IRequest<KpiLayoutDto>
{
    /// <summary>Gets the cockpit edited.</summary>
    public Optional<Guid?> DashboardId { get; init; }

    /// <summary>Gets the role of a new cockpit.</summary>
    public Optional<string?> Role { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> CustomTitle { get; init; }

    /// <summary>Gets the reload interval.</summary>
    public Optional<int?> RefreshIntervalSeconds { get; init; }

    /// <summary>Gets the version the caller edited.</summary>
    public Optional<int?> ExpectedVersion { get; init; }

    /// <summary>Gets the widgets.</summary>
    public IReadOnlyList<KpiWidgetInput> Widgets { get; init; } = [];
}
