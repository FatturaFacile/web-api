// <copyright file="CockpitKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Kpis;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>The KPIs of the window.</summary>
/// <param name="WindowDays">The days.</param>
/// <param name="Orders">The orders.</param>
/// <param name="Quality">The quality.</param>
/// <param name="Variances">The variances.</param>
public sealed record CockpitKpisDto(int WindowDays, KpiOrdersDto Orders, KpiQualityDto Quality, KpiVariancesDto Variances);
