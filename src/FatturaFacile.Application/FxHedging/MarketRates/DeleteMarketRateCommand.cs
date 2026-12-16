// <copyright file="DeleteMarketRateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.MarketRates;

/// <summary>Deletes a market rate of the company; the baseline rows are read-only and count as not found.</summary>
/// <param name="Id">The rate.</param>
public sealed record DeleteMarketRateCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
