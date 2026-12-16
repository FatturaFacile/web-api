// <copyright file="ListInterestRatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.InterestRates;

/// <summary>Lists the interest rate periods, the newest first.</summary>
/// <param name="Jurisdiction">The jurisdiction to keep, or <see langword="null"/> for both.</param>
public sealed record ListInterestRatesQuery(string? Jurisdiction) : IQuery<IReadOnlyList<InterestRateDto>>;
