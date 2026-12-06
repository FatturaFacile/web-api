// <copyright file="SyncExchangeRatesResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Settings.ExchangeRates;

/// <summary>
/// The outcome of <see cref="SyncExchangeRatesCommand"/>.
/// </summary>
/// <param name="EffectiveDate">The day the rates were stored for, "yyyy-MM-dd".</param>
/// <param name="SyncedPairs">The number of currency pairs stored.</param>
public sealed record SyncExchangeRatesResult(string EffectiveDate, int SyncedPairs);
