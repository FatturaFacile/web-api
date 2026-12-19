// <copyright file="GetFrontierOverviewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets the workers residing in Italy of the company in a year.</summary>
/// <param name="Year">The calendar year.</param>
/// <param name="Version">The version of the layout, accepted for compatibility.</param>
public sealed record GetFrontierOverviewQuery(int? Year, string? Version) : IQuery<FrontierOverviewDto>, IPayrollYearRequest;
