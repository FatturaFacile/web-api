// <copyright file="SaveTaxProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Creates or replaces the tax profile of a country.
/// </summary>
/// <param name="Country">The country.</param>
/// <param name="Regime">The VAT regime.</param>
/// <param name="AnnualTurnover">The annual turnover.</param>
/// <param name="CompensationOverrides">The compensation percentages by product kind.</param>
public sealed record SaveTaxProfileCommand(
    string? Country,
    string? Regime,
    decimal? AnnualTurnover,
    IReadOnlyDictionary<string, decimal>? CompensationOverrides) : ICommand<TaxProfileDto>;
