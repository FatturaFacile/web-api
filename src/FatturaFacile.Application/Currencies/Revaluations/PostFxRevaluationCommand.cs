// <copyright file="PostFxRevaluationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>Posts a draft revaluation to the ledger, once; the same key replays the posting.</summary>
/// <param name="Id">The revaluation.</param>
public sealed record PostFxRevaluationCommand(Guid Id) : ICommand<CurrencyFxRevaluationDto>, ITransactionalRequest
{
    /// <summary>Gets the "Idempotency-Key" of the request, 8 to 100 characters.</summary>
    [JsonIgnore]
    public string? RequestKey { get; init; }
}
