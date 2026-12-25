// <copyright file="ReplaceExchangeRatesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Replaces the rates of a perimeter.</summary>
/// <param name="PerimeterId">The perimeter.</param>
/// <param name="Rates">The new set of rates.</param>
public sealed record ReplaceExchangeRatesCommand(Guid PerimeterId, IReadOnlyList<ExchangeRateInput>? Rates)
    : ICommand<IReadOnlyList<ExchangeRateDto>>, ITransactionalRequest;
