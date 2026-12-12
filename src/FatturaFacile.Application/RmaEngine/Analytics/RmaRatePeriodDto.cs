// <copyright file="RmaRatePeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Analytics;

/// <summary>
/// The period of the return rate analytics.
/// </summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record RmaRatePeriodDto(DateOnly From, DateOnly To);
