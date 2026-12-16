// <copyright file="GetDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Dashboard;

/// <summary>Reads the figures of the dunning dashboard.</summary>
public sealed record GetDashboardQuery : IQuery<DashboardDto>
{
    /// <summary>Gets the day the figures are calculated for, as query-string text; today by default.</summary>
    public Optional<string?> AsOf { get; init; }
}
