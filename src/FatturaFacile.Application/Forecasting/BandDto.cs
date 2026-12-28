// <copyright file="BandDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>An estimate as three quantiles: p10 pessimistic, p50 expected, p90 optimistic.</summary>
/// <param name="P10">The pessimistic value.</param>
/// <param name="P50">The expected value.</param>
/// <param name="P90">The optimistic value.</param>
public sealed record BandDto(decimal P10, decimal P50, decimal P90);
