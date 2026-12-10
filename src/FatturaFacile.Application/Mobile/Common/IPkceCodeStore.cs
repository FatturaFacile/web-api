// <copyright file="IPkceCodeStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// Keeps the single-use authorization codes of the PKCE flow for their short life (Laravel "Cache" of the
/// "PkceAuthorizationService").
/// </summary>
public interface IPkceCodeStore
{
    /// <summary>Stores a grant under the hash of its code.</summary>
    /// <param name="codeHash">The hash of the code.</param>
    /// <param name="grant">The grant.</param>
    /// <param name="lifetime">How long the code can be redeemed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the grant is stored.</returns>
    public Task SaveAsync(string codeHash, PkceGrant grant, TimeSpan lifetime, CancellationToken cancellationToken);

    /// <summary>Takes a grant out of the store; a code is single use even when the redemption then fails.</summary>
    /// <param name="codeHash">The hash of the code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The grant, or <see langword="null"/> when the code is unknown, used or expired.</returns>
    public Task<PkceGrant?> TakeAsync(string codeHash, CancellationToken cancellationToken);
}
