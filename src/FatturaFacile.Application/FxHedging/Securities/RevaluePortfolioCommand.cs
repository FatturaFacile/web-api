// <copyright file="RevaluePortfolioCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Revalues the open positions in one batch: the market prices, the accrued coupon (rateo) and the unrealised result.</summary>
public sealed record RevaluePortfolioCommand : ICommand<RevalueResultDto>, ITransactionalRequest
{
    /// <summary>Gets the day of the valuation; absent is today.</summary>
    public Optional<DateOnly?> AsOf { get; init; }

    /// <summary>Gets a value indicating whether a year-end valuation movement is booked on every position.</summary>
    public Optional<bool?> RecordYearEnd { get; init; }

    /// <summary>Gets the new market prices by position.</summary>
    public Optional<IReadOnlyDictionary<string, decimal>?> Prices { get; init; }
}
