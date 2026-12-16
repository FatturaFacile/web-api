// <copyright file="GetBudgetDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Dashboard;

/// <summary>Reads the overview.</summary>
/// <param name="VersionId">version_id.</param>
/// <param name="ThroughPeriod">through_period, 0 to 12.</param>
public sealed record GetBudgetDashboardQuery(string? VersionId, string? ThroughPeriod) : IQuery<BudgetDashboardDto>;
