// <copyright file="ForecastPayrollQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Forecasts the payroll cost of a month from the salaries of the working employees.</summary>
/// <param name="PeriodCode">The month, yyyy-MM; the current one when missing.</param>
public sealed record ForecastPayrollQuery(string? PeriodCode) : IRequest<PayrollForecastDto>;
