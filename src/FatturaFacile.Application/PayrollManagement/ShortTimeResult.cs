// <copyright file="ShortTimeResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The compensation of an employee for a month of short-time work.</summary>
/// <param name="InsuredSalary">The monthly salary the compensation is based on, capped to the insured maximum.</param>
/// <param name="LostHours">The hours of work lost.</param>
/// <param name="HourlyWage">The hourly wage the compensation is based on.</param>
/// <param name="Compensation">The compensation.</param>
public sealed record ShortTimeResult(decimal InsuredSalary, decimal LostHours, decimal HourlyWage, decimal Compensation);
