// <copyright file="CurrencyExposureTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Currencies.Exposure;

/// <summary>The totals of the currencies that have a rate.</summary>
/// <param name="HistoricalValue">The book value.</param>
/// <param name="CurrentValue">The value at the closing rates.</param>
/// <param name="UnrealizedGainLoss">The unrealised gain or loss.</param>
public sealed record CurrencyExposureTotalsDto(string HistoricalValue, string CurrentValue, string UnrealizedGainLoss);
