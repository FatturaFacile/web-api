// <copyright file="ISsoStateStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Short-lived, single-use storage of the state of a single sign-on flow. Keys are hashes of the opaque state value
/// sent to the identity provider, never the value itself. The default implementation is in memory: register a shared
/// store (cache or database) when the API runs on more than one node.
/// </summary>
public interface ISsoStateStore
{
    /// <summary>
    /// Stores a flow.
    /// </summary>
    /// <param name="key">The hashed state.</param>
    /// <param name="state">The flow.</param>
    /// <param name="lifetime">How long the flow stays valid.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the flow is stored.</returns>
    public Task SaveAsync(string key, SsoLoginState state, TimeSpan lifetime, CancellationToken cancellationToken);

    /// <summary>
    /// Reads and removes a flow.
    /// </summary>
    /// <param name="key">The hashed state.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The flow, or <see langword="null"/> when unknown, used or expired.</returns>
    public Task<SsoLoginState?> TakeAsync(string key, CancellationToken cancellationToken);
}
