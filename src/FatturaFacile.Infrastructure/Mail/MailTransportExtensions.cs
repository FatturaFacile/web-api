// <copyright file="MailTransportExtensions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Infrastructure.Mail;

/// <summary>Delivery for the operations that must not fail because of the mail server.</summary>
public static class MailTransportExtensions
{
    /// <summary>Delivers a message and reports a failure as a result; the transport has already logged it.</summary>
    /// <param name="transport">The transport.</param>
    /// <param name="mail">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with true when the server accepted the message.</returns>
    public static Task<bool> TrySendAsync(this IMailTransport transport, OutgoingMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transport);
        ArgumentNullException.ThrowIfNull(mail);
        return TrySendCoreAsync(transport, mail, cancellationToken);
    }

    private static async Task<bool> TrySendCoreAsync(IMailTransport transport, OutgoingMail mail, CancellationToken cancellationToken)
    {
        try
        {
            await transport.SendAsync(mail, cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (ServiceUnavailableException)
        {
            return false;
        }
    }
}
