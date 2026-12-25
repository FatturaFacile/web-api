// <copyright file="EntityMetricsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The size figures the thresholds are checked against.</summary>
/// <param name="TotalAssets">The total assets.</param>
/// <param name="Revenue">The revenue.</param>
/// <param name="AverageEmployees">The average employees.</param>
public sealed record EntityMetricsDto(string TotalAssets, string Revenue, string AverageEmployees);
