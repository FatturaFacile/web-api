// <copyright file="KpiQualityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Kpis;

/// <summary>The quantities confirmed in the window.</summary>
/// <param name="GoodQuantity">The good quantity.</param>
/// <param name="ScrapQuantity">The scrapped quantity.</param>
/// <param name="ScrapRatePercent">The scrap share.</param>
public sealed record KpiQualityDto(decimal GoodQuantity, decimal ScrapQuantity, decimal? ScrapRatePercent);
