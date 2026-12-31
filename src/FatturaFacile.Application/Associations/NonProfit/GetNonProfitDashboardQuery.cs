// <copyright file="GetNonProfitDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>Reads the dashboard of a year.</summary>
/// <param name="Year">The year, the current one when not given.</param>
public sealed record GetNonProfitDashboardQuery(int? Year) : IRequest<NonProfitDashboardDto>;
