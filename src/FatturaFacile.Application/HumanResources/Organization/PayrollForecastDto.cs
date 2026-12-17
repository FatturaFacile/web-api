// <copyright file="PayrollForecastDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>The payroll cost forecast of a month.</summary>
/// <param name="PeriodCode">The month, yyyy-MM.</param>
/// <param name="ActiveHeadcount">The number of working employees.</param>
/// <param name="EstimatedPayrollOutflow">The monthly outflow including employer contributions.</param>
/// <param name="AccrualAmount">The monthly accrual of deferred pay.</param>
public sealed record PayrollForecastDto(string PeriodCode, int ActiveHeadcount, decimal EstimatedPayrollOutflow, decimal AccrualAmount);
