// <copyright file="DemurrageTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>The commercial terms of a custody, frozen on the outbound movement.</summary>
public sealed record DemurrageTerms(int FreeDays, decimal DailyRate, int GraceDays, int? BuyoutThresholdDays, decimal ReplacementPrice, string Currency, string Source);
