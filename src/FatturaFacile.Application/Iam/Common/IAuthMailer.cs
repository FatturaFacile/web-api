// <copyright file="IAuthMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Common;

/// <summary>
/// Delivers the messages of the authentication flows. The platform has no mail transport yet: the default
/// implementation only logs that a message was produced (never the token) and discards it, so register an SMTP or
/// provider based implementation to deliver reset and verification links.
/// </summary>
public interface IAuthMailer
{
    /// <summary>
    /// Sends a message.
    /// </summary>
    /// <param name="mail">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the message was handed to the transport.</returns>
    public Task SendAsync(AuthMail mail, CancellationToken cancellationToken);
}
