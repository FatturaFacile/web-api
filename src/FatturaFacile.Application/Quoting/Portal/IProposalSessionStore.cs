// <copyright file="IProposalSessionStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// The short-lived state of the customer portal of a proposal: the wrong PIN attempts and the sessions opened with the PIN
/// (Laravel keeps both in the cache).
/// </summary>
public interface IProposalSessionStore
{
    /// <summary>
    /// Counts the wrong PIN attempts of a proposal still inside their window.
    /// </summary>
    /// <param name="quoteId">The quote revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The attempts.</returns>
    public Task<int> CountFailuresAsync(Guid quoteId, CancellationToken cancellationToken);

    /// <summary>
    /// Records a wrong PIN; the count restarts when the window of the last attempt ends.
    /// </summary>
    /// <param name="quoteId">The quote revision.</param>
    /// <param name="window">How long the attempts are counted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the attempt is recorded.</returns>
    public Task RegisterFailureAsync(Guid quoteId, TimeSpan window, CancellationToken cancellationToken);

    /// <summary>
    /// Forgets the wrong PIN attempts of a proposal.
    /// </summary>
    /// <param name="quoteId">The quote revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the attempts are forgotten.</returns>
    public Task ClearFailuresAsync(Guid quoteId, CancellationToken cancellationToken);

    /// <summary>
    /// Opens a session for a proposal.
    /// </summary>
    /// <param name="quoteId">The quote revision.</param>
    /// <param name="lifetime">How long the session stays valid.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The session token the customer sends back.</returns>
    public Task<string> OpenSessionAsync(Guid quoteId, TimeSpan lifetime, CancellationToken cancellationToken);

    /// <summary>
    /// Checks a session of a proposal.
    /// </summary>
    /// <param name="quoteId">The quote revision.</param>
    /// <param name="session">The session token, if the customer sent one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the session is open for this proposal.</returns>
    public Task<bool> IsSessionValidAsync(Guid quoteId, string? session, CancellationToken cancellationToken);
}
