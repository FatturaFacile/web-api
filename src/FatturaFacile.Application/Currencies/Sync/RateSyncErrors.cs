// <copyright file="RateSyncErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Currencies.Sync;

/// <summary>The refusals of the rate synchronisation.</summary>
public static class RateSyncErrors
{
    /// <summary>The code of a provider that is already queued or running.</summary>
    public const string AlreadyRunningCode = "currency_sync_already_running";

    /// <summary>Builds the refusal of a provider that is already queued or running.</summary>
    /// <param name="provider">The provider.</param>
    /// <returns>The exception.</returns>
    public static ConflictException AlreadyRunning(string provider)
    {
        ArgumentNullException.ThrowIfNull(provider);
        var name = provider.ToUpperInvariant();
        return new ConflictException(AlreadyRunningCode, $"A synchronisation of {name} is already queued or running.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["provider"] = name });
    }
}
