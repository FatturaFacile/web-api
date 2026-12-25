// <copyright file="ListExchangeRatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Lists the rates of a perimeter.</summary>
/// <param name="PerimeterId">The perimeter.</param>
public sealed record ListExchangeRatesQuery(Guid PerimeterId)
    : IQuery<IReadOnlyList<ExchangeRateDto>>;
