// <copyright file="ExchangeRateQuote.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Settings.ExchangeRates;

/// <summary>
/// A rate published by a rate feed.
/// </summary>
/// <param name="Source">The source currency.</param>
/// <param name="Target">The target currency.</param>
/// <param name="Rate">The rate, greater than zero.</param>
public sealed record ExchangeRateQuote(string Source, string Target, decimal Rate);
