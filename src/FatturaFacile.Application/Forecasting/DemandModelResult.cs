// <copyright file="DemandModelResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>The output of the demand model.</summary>
/// <param name="Predictions">One value per forecast month, never negative.</param>
/// <param name="ResidualStdDev">The standard deviation of the one-step errors.</param>
/// <param name="SeasonalityIndex">The seasonal factor of the first forecast month.</param>
/// <param name="Model">The model that won: holt_winters or mean.</param>
public sealed record DemandModelResult(IReadOnlyList<double> Predictions, double ResidualStdDev, double SeasonalityIndex, string Model);
