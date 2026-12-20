// <copyright file="LoggingPortalMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.Portal;

/// <summary>
/// Default <see cref="IPortalMailer"/> that logs portal authentication email dispatch without exposing secrets.
/// </summary>
/// <param name="logger">The logger.</param>
public sealed partial class LoggingPortalMailer(ILogger<LoggingPortalMailer> logger) : IPortalMailer
{
    /// <inheritdoc/>
    public Task SendMagicLinkAsync(PortalMagicLinkMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mail);
        LogMagicLinkDiscarded(logger, mail.ExpiresInMinutes);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task SendOtpAsync(PortalOtpMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mail);
        LogOtpDiscarded(logger, mail.ExpiresInMinutes);
        return Task.CompletedTask;
    }

    [LoggerMessage(EventId = 4101, Level = LogLevel.Warning, Message = "No mail transport is configured: customer portal magic link expiring in {ExpiresInMinutes} minutes was not delivered")]
    private static partial void LogMagicLinkDiscarded(ILogger logger, int expiresInMinutes);

    [LoggerMessage(EventId = 4102, Level = LogLevel.Warning, Message = "No mail transport is configured: customer portal OTP expiring in {ExpiresInMinutes} minutes was not delivered")]
    private static partial void LogOtpDiscarded(ILogger logger, int expiresInMinutes);
}
