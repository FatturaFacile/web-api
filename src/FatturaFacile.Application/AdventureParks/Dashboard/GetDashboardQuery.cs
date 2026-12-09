// <copyright file="GetDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.Dashboard;

/// <summary>
/// Gets the dashboard of a day: slots, visitors on the course, tickets and alerts.
/// </summary>
/// <param name="Date">The day as "yyyy-MM-dd", today when empty.</param>
public sealed record GetDashboardQuery(string? Date) : IRequest<DashboardDto>;
