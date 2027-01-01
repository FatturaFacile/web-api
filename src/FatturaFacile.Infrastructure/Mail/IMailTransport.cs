// <copyright file="IMailTransport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Mail;

/// <summary>The installation mail server, shared by every mailer of the platform.</summary>
public interface IMailTransport
{
    /// <summary>Gets a value indicating whether a mail server is configured.</summary>
    public bool IsConfigured { get; }

    /// <summary>Delivers a message to the mail server. Nothing is retried.</summary>
    /// <param name="mail">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the server accepted the message.</returns>
    /// <exception cref="Application.Exceptions.ServiceUnavailableException">No server is configured, or it did not accept the message.</exception>
    public Task SendAsync(OutgoingMail mail, CancellationToken cancellationToken);
}
