// <copyright file="GetTeleworkDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets the HR dashboard of the 25 % teleworking threshold.</summary>
/// <param name="Filter">The year.</param>
public sealed record GetTeleworkDashboardQuery(FrontierFilter Filter) : IQuery<FrontierDashboardDto>, IFrontierFiltered;
