// <copyright file="IPasskeyCeremonyStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// Keeps the short-lived state of a WebAuthn ceremony (the serialized options holding the challenge). The default
/// implementation is in memory and therefore single node: register a distributed store to scale out.
/// </summary>
public interface IPasskeyCeremonyStore
{
    /// <summary>
    /// Stores the state of a ceremony.
    /// </summary>
    /// <param name="ceremonyId">The ceremony identifier.</param>
    /// <param name="payload">The serialized state.</param>
    /// <param name="lifetime">How long the state stays valid.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the state is stored.</returns>
    public Task SaveAsync(Guid ceremonyId, string payload, TimeSpan lifetime, CancellationToken cancellationToken);

    /// <summary>
    /// Reads and removes the state of a ceremony: a ceremony can be completed only once.
    /// </summary>
    /// <param name="ceremonyId">The ceremony identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored state, or <see langword="null"/> when unknown or expired.</returns>
    public Task<string?> TakeAsync(Guid ceremonyId, CancellationToken cancellationToken);
}
