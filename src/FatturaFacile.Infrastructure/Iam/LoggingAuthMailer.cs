// <copyright file="LoggingAuthMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.Iam;

/// <summary>
/// The default <see cref="IAuthMailer"/>: the platform has no mail transport, so the message is only noted in the log
/// (kind and expiry; never the recipient or the token) and discarded. Register a transport-backed implementation to
/// deliver password reset and verification links.
/// </summary>
/// <param name="logger">The logger.</param>
public sealed partial class LoggingAuthMailer(ILogger<LoggingAuthMailer> logger) : IAuthMailer
{
    /// <inheritdoc/>
    public Task SendAsync(AuthMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mail);
        LogDiscarded(logger, mail.Kind, mail.ExpiresAt);
        return Task.CompletedTask;
    }

    [LoggerMessage(EventId = 4100, Level = LogLevel.Warning, Message = "No mail transport is configured: the {Kind} message expiring at {ExpiresAt:O} was not delivered")]
    private static partial void LogDiscarded(ILogger logger, AuthMailKind kind, DateTime expiresAt);
}
