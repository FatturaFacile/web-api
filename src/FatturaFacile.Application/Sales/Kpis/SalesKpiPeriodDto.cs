// <copyright file="SalesKpiPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Kpis;

/// <summary>
/// The period of the sales indicators.
/// </summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record SalesKpiPeriodDto(DateOnly From, DateOnly To);
