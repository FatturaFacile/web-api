// <copyright file="CrmForecastPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>A range of days.</summary>
/// <param name="Start">The first day.</param>
/// <param name="End">The last day.</param>
public sealed record CrmForecastPeriodDto(DateOnly Start, DateOnly End);
