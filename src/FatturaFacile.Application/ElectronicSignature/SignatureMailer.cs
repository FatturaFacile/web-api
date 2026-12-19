// <copyright file="SignatureMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Sends the messages of the signature workflow; a message that cannot be sent never undoes a signature that was already applied.</summary>
/// <param name="notifier">The mail transport.</param>
/// <param name="logger">The logger.</param>
public sealed partial class SignatureMailer(ISignatureNotifier notifier, ILogger<SignatureMailer> logger)
{
    /// <summary>Sends a message and swallows the failure of the transport.</summary>
    /// <param name="mail">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SendAsync(SignatureMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mail);
        return SendCoreAsync(mail, cancellationToken);
    }

    /// <summary>Sends a message to a recipient of an envelope.</summary>
    /// <param name="kind">The kind: request, reminder or completed.</param>
    /// <param name="envelope">The envelope.</param>
    /// <param name="recipient">The recipient.</param>
    /// <param name="token">The secret of the signing link, for the request and the reminder.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ToRecipientAsync(string kind, SignatureEnvelope envelope, SignatureRecipient recipient, string? token, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        ArgumentNullException.ThrowIfNull(recipient);
        return SendCoreAsync(
            new SignatureMail(kind, recipient.Email, recipient.FullName, envelope.CreatedBy, envelope.Locale, envelope.Title, envelope.Subject, envelope.Message, token, envelope.VerificationCode, envelope.ExpiresAt, Reason: null),
            cancellationToken);
    }

    /// <summary>Sends a message to the user who created the envelope.</summary>
    /// <param name="kind">The kind: declined or expired.</param>
    /// <param name="envelope">The envelope.</param>
    /// <param name="recipientName">The name of the recipient the message is about.</param>
    /// <param name="reason">Why the recipient declined.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ToOwnerAsync(string kind, SignatureEnvelope envelope, string recipientName, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        return SendCoreAsync(
            new SignatureMail(kind, ToEmail: null, recipientName, envelope.CreatedBy, envelope.Locale, envelope.Title, envelope.Subject, envelope.Message, Token: null, envelope.VerificationCode, envelope.ExpiresAt, reason),
            cancellationToken);
    }

    [LoggerMessage(EventId = 8101, Level = LogLevel.Warning, Message = "A signature notification could not be sent: {Kind}")]
    private static partial void LogNotificationFailed(ILogger logger, Exception exception, string kind);

    private async Task SendCoreAsync(SignatureMail mail, CancellationToken cancellationToken)
    {
        try
        {
            await notifier.SendAsync(mail, cancellationToken).ConfigureAwait(false);
        }
#pragma warning disable CA1031 // A notification that cannot be sent must not undo a signature that was already applied.
        catch (Exception exception) when (exception is not OperationCanceledException)
#pragma warning restore CA1031
        {
            LogNotificationFailed(logger, exception, mail.Kind);
        }
    }
}
