// <copyright file="SyncExchangeRatesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Settings.ExchangeRates;

/// <summary>
/// Copies the latest central bank rates into the active tenant ("POST /api/v1/settings/exchange-rates/sync").
/// </summary>
public sealed record SyncExchangeRatesCommand : ICommand<SyncExchangeRatesResult>, ITransactionalRequest, IIdempotentRequest
{
    /// <inheritdoc/>
    [JsonIgnore]
    public string? IdempotencyKey { get; init; }
}
