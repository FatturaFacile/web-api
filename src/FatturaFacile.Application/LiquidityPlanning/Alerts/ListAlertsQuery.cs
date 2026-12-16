// <copyright file="ListAlertsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.Alerts;

/// <summary>Lists the alert history, newest first, up to 200 alerts (Laravel "AlertIndexRequest").</summary>
public sealed record ListAlertsQuery : IQuery<IReadOnlyList<LiquidityAlertDto>>
{
    /// <summary>Gets the status filter: open, acknowledged or resolved; every status when left out.</summary>
    public Optional<string?> Status { get; init; }
}
