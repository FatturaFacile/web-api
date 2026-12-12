// <copyright file="CastellettoSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Lists;

namespace FatturaFacile.Application.BillsPortfolio.Dashboard;

/// <summary>The castelletto of the company.</summary>
/// <param name="CeilingAmount">The ceilings.</param>
/// <param name="UsedAmount">What is drawn.</param>
/// <param name="AvailableAmount">What is free.</param>
/// <param name="UtilizationPercentage">The utilisation.</param>
/// <param name="TrafficLight">The traffic light.</param>
/// <param name="Banks">By bank account.</param>
public sealed record CastellettoSummaryDto(
    decimal CeilingAmount,
    decimal UsedAmount,
    decimal AvailableAmount,
    decimal UtilizationPercentage,
    string TrafficLight,
    IReadOnlyList<CastellettoDto> Banks);
