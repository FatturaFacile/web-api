// <copyright file="KpiOrdersDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Kpis;

/// <summary>The orders completed in the window.</summary>
/// <param name="Completed">The count.</param>
/// <param name="AverageLeadTimeDays">Actual start to actual end.</param>
/// <param name="OnTimePercent">The share done by the planned end date.</param>
public sealed record KpiOrdersDto(int Completed, decimal? AverageLeadTimeDays, decimal? OnTimePercent);
