// <copyright file="DssScenarioDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The scenario that was applied.</summary>
/// <param name="PricePct">The price change.</param>
/// <param name="CogsPct">The cost of goods change.</param>
/// <param name="OpexPct">The operating expense change.</param>
/// <param name="DsoDaysDelta">The change of days sales outstanding.</param>
/// <param name="FxShiftPct">The currency shift.</param>
/// <param name="FteDelta">The change of full time equivalents.</param>
public sealed record DssScenarioDto(decimal PricePct, decimal CogsPct, decimal OpexPct, decimal DsoDaysDelta, decimal FxShiftPct, decimal FteDelta);
