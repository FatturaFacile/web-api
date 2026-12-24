// <copyright file="ImportExchangeRatesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Stores euro reference rates; a day and currency already stored is updated.</summary>
public sealed record ImportExchangeRatesCommand : IRequest<ExchangeRatesStoredDto>
{
    /// <summary>Gets the rates.</summary>
    public IReadOnlyList<ExchangeRateEntry>? Rates { get; init; }
}
