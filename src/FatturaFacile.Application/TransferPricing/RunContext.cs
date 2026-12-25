// <copyright file="RunContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A checked run input with its agreements.</summary>
/// <param name="Agreements">The agreements by contract code.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="ExchangeRate">The rate.</param>
/// <param name="Currency">The currency.</param>
/// <param name="PeriodKind">The period kind.</param>
/// <param name="Overrides">The reclassifications by source.</param>
public sealed record RunContext(
    IReadOnlyList<TransferPricingAgreement> Agreements,
    DateOnly From,
    DateOnly To,
    decimal ExchangeRate,
    string Currency,
    string PeriodKind,
    IReadOnlyDictionary<string, RunOverride> Overrides);
