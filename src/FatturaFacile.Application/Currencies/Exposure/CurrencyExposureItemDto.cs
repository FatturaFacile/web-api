// <copyright file="CurrencyExposureItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Currencies.Exposure;

/// <summary>The exposure in one foreign currency; the amounts are decimal strings.</summary>
/// <param name="Currency">The currency.</param>
/// <param name="Receivables">The open receivables, in the currency.</param>
/// <param name="Payables">The open payables, in the currency, as a positive amount.</param>
/// <param name="Bank">The bank balances, in the currency.</param>
/// <param name="Cash">The cash balances, in the currency.</param>
/// <param name="NetAmount">The net position, in the currency.</param>
/// <param name="HistoricalValue">The book value in the functional currency.</param>
/// <param name="CurrentValue">The value at the closing rate, or <see langword="null"/> without a rate.</param>
/// <param name="ClosingRate">The rate used, or <see langword="null"/> without a rate.</param>
/// <param name="UnrealizedGainLoss">The unrealised gain or loss, or <see langword="null"/> without a rate.</param>
/// <param name="RateMissing">Whether no rate applies within the window.</param>
public sealed record CurrencyExposureItemDto(
    string Currency,
    string Receivables,
    string Payables,
    string Bank,
    string Cash,
    string NetAmount,
    string HistoricalValue,
    string? CurrentValue,
    string? ClosingRate,
    string? UnrealizedGainLoss,
    bool RateMissing);
