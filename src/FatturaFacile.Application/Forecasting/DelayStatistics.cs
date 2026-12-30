// <copyright file="DelayStatistics.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>The recency-weighted statistics of the payment delays.</summary>
/// <param name="Mean">The weighted mean delay in days.</param>
/// <param name="StdDev">The weighted standard deviation in days.</param>
/// <param name="OnTimeProbability">The weighted share of invoices paid on time.</param>
/// <param name="Count">The number of samples.</param>
public sealed record DelayStatistics(double Mean, double StdDev, double OnTimeProbability, int Count);
