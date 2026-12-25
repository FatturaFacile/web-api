// <copyright file="ExchangeRateInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A rate to store.</summary>
/// <param name="NodeId">The entity, if any.</param>
/// <param name="Currency">The currency.</param>
/// <param name="RateType">The rate type.</param>
/// <param name="Rate">The rate.</param>
/// <param name="RateDate">The date of the rate.</param>
public sealed record ExchangeRateInput(Guid? NodeId, string? Currency, string? RateType, decimal? Rate, DateOnly? RateDate);
