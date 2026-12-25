// <copyright file="EligibilityLimitsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The thresholds applied.</summary>
/// <param name="AssetsLimit">The total assets threshold.</param>
/// <param name="RevenueLimit">The revenue threshold.</param>
/// <param name="EmployeesLimit">The employees threshold.</param>
public sealed record EligibilityLimitsDto(string AssetsLimit, string RevenueLimit, int EmployeesLimit);
