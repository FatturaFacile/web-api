// <copyright file="IPecMailboxProbe.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Connection;

/// <summary>
/// Checks a certified mailbox without sending any message. Failures are reported as <see langword="false"/>: the
/// network seen by the server is never described to the caller.
/// </summary>
public interface IPecMailboxProbe
{
    /// <summary>
    /// Connects and logs in to the SMTP server.
    /// </summary>
    /// <param name="endpoint">The server.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns><see langword="true"/> when the login is accepted.</returns>
    public Task<bool> CanSendAsync(PecEndpoint endpoint, CancellationToken cancellationToken);

    /// <summary>
    /// Connects, logs in to the IMAP server and opens the inbox.
    /// </summary>
    /// <param name="endpoint">The server.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns><see langword="true"/> when the inbox opens.</returns>
    public Task<bool> CanReceiveAsync(PecEndpoint endpoint, CancellationToken cancellationToken);
}
