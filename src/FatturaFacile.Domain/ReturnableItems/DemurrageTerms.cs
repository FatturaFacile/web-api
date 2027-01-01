// <copyright file="DemurrageTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>The commercial terms of a custody, frozen on the outbound movement.</summary>
/// <param name="FreeDays">The free days.</param>
/// <param name="DailyRate">The daily rate.</param>
/// <param name="GraceDays">The grace days.</param>
/// <param name="BuyoutThresholdDays">The buyout threshold days.</param>
/// <param name="ReplacementPrice">The replacement price.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Source">The source.</param>
public sealed record DemurrageTerms(int FreeDays, decimal DailyRate, int GraceDays, int? BuyoutThresholdDays, decimal ReplacementPrice, string Currency, string Source);
