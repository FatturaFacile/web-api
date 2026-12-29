// <copyright file="ICertifiedMailConnector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Reaches certified mailboxes (IMAP/S, SMTP/S and the Swiss platform APIs). Failures are
/// <see cref="CertifiedMailConnectionException"/>.
/// </summary>
public interface ICertifiedMailConnector
{
    /// <summary>Checks the connection and the login without reading or sending.</summary>
    /// <param name="settings">The mailbox.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The details.</returns>
    public Task<ConnectionCheck> TestAsync(MailboxSettings settings, CancellationToken cancellationToken);

    /// <summary>Reads the messages after the stored cursor.</summary>
    /// <param name="settings">The mailbox.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The messages.</returns>
    public Task<MailboxFetch> FetchAsync(MailboxSettings settings, CancellationToken cancellationToken);

    /// <summary>Hands a message over to the certified channel: the platform API, or SMTP/S.</summary>
    /// <param name="settings">The mailbox.</param>
    /// <param name="mail">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SendAsync(MailboxSettings settings, OutboundMail mail, CancellationToken cancellationToken);
}
