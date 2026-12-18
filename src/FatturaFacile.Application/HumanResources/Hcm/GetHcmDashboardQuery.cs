// <copyright file="GetHcmDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Hcm;

/// <summary>Builds the dashboard of the human capital.</summary>
/// <param name="Days">The days of the window of expiries; 60 when it is null.</param>
/// <param name="Year">The year of the payroll month; the previous month when it is null.</param>
/// <param name="Month">The month of the payroll month.</param>
public sealed record GetHcmDashboardQuery(int? Days, int? Year, int? Month) : IRequest<HcmDashboardDto>;
