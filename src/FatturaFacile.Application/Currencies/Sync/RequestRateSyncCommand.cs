// <copyright file="RequestRateSyncCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Currencies.Sync;

/// <summary>The "update now" of the exchange rates: one run per provider, ECB and SNB when none is named.</summary>
public sealed record RequestRateSyncCommand : ICommand<RateSyncResultDto>, ITransactionalRequest
{
    /// <summary>Gets the providers to read, "ecb", "snb" or "estv"; empty for the default ones.</summary>
    public IReadOnlyList<string>? Providers { get; init; }
}
