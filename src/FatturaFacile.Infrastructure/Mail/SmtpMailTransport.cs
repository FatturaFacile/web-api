// <copyright file="SmtpMailTransport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Net.Sockets;
using FatturaFacile.Application.Exceptions;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace FatturaFacile.Infrastructure.Mail;

/// <summary>
/// Sends through SMTP with MailKit, one connection per message. Neither the recipient, the content nor the password is
/// ever logged.
/// </summary>
/// <param name="options">The server.</param>
/// <param name="logger">The logger.</param>
public sealed partial class SmtpMailTransport(IOptions<MailOptions> options, ILogger<SmtpMailTransport> logger) : IMailTransport
{
    /// <summary>The code of the problem raised when no mail server is configured.</summary>
    public const string NotConfiguredCode = "mail_not_configured";

    /// <summary>The code of the problem raised when the mail server did not accept a message.</summary>
    public const string DeliveryFailedCode = "mail_delivery_failed";

    /// <inheritdoc/>
    public bool IsConfigured => options.Value.IsConfigured;

    /// <inheritdoc/>
    public Task SendAsync(OutgoingMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mail);
        return SendCoreAsync(mail, cancellationToken);
    }

    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP004:Don't ignore created IDisposable", Justification = "The message owns its parts and disposes them.")]
    private static MimeMessage Compose(OutgoingMail mail, MailOptions settings)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(settings.FromName, settings.FromAddress ?? string.Empty));
        var to = MailboxAddress.Parse(mail.To);
        to.Name = mail.ToName;
        message.To.Add(to);
        message.Subject = mail.Subject.ReplaceLineEndings(" ");
        var body = new BodyBuilder();
        if (mail.IsHtml)
        {
            body.HtmlBody = mail.Body;
        }
        else
        {
            body.TextBody = mail.Body;
        }

        foreach (var file in mail.Attachments)
        {
            var type = ContentType.TryParse(file.ContentType, out var parsed) ? parsed : new ContentType("application", "octet-stream");
            _ = body.Attachments.Add(file.FileName, file.Content.ToArray(), type);
        }

        message.Body = body.ToMessageBody();
        return message;
    }

    private static SecureSocketOptions Socket(MailSecurityMode mode) => mode switch
    {
        MailSecurityMode.SslOnConnect => SecureSocketOptions.SslOnConnect,
        MailSecurityMode.Auto => SecureSocketOptions.StartTlsWhenAvailable,
        MailSecurityMode.None => SecureSocketOptions.None,
        MailSecurityMode.StartTls => SecureSocketOptions.StartTls,
        _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown security mode."),
    };

    private static ServiceUnavailableException Failed() => new(DeliveryFailedCode, "The mail server did not accept the message.");

    private static bool IsProtocolFailure(Exception exception) =>
        exception is SmtpProtocolException or AuthenticationException or SslHandshakeException;

    private static bool IsConnectionFailure(Exception exception) =>
        exception is ServiceNotConnectedException or ServiceNotAuthenticatedException or IOException;

    private static bool IsNetworkFailure(Exception exception) =>
        exception is SocketException or TimeoutException or NotSupportedException;

    private static bool IsContentFailure(Exception exception) =>
        exception is ParseException or FormatException or ArgumentException;

    [LoggerMessage(EventId = 4300, Level = LogLevel.Warning, Message = "The mail server did not accept a message: {Reason}")]
    private static partial void LogFailed(ILogger logger, string reason);

    private static async Task DeliverAsync(MimeMessage message, MailOptions settings, CancellationToken cancellationToken)
    {
        var client = new SmtpClient { Timeout = settings.TimeoutSeconds * 1000 };
        await using (client.ConfigureAwait(false))
        {
            await client.ConnectAsync(settings.Host ?? string.Empty, settings.Port, Socket(settings.Security), cancellationToken).ConfigureAwait(false);
            if (!string.IsNullOrWhiteSpace(settings.Username))
            {
                await client.AuthenticateAsync(settings.Username, settings.Password ?? string.Empty, cancellationToken).ConfigureAwait(false);
            }

            _ = await client.SendAsync(message, cancellationToken).ConfigureAwait(false);
            await client.DisconnectAsync(quit: true, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task SendCoreAsync(OutgoingMail mail, CancellationToken cancellationToken)
    {
        var settings = options.Value;
        if (!settings.IsConfigured)
        {
            throw new ServiceUnavailableException(NotConfiguredCode, "No mail transport is configured.");
        }

        try
        {
            using var message = Compose(mail, settings);
            using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            limit.CancelAfter(TimeSpan.FromSeconds(settings.TimeoutSeconds));
            await DeliverAsync(message, settings, limit.Token).ConfigureAwait(false);
        }
        catch (SmtpCommandException exception)
        {
            // The text of the exception can repeat an address: only the status is logged.
            LogFailed(logger, "status " + exception.StatusCode);
            throw Failed();
        }
        catch (Exception exception) when (IsProtocolFailure(exception) || IsConnectionFailure(exception) || IsNetworkFailure(exception) || IsContentFailure(exception))
        {
            LogFailed(logger, exception.GetType().Name);
            throw Failed();
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            LogFailed(logger, "timeout");
            throw Failed();
        }
    }
}
