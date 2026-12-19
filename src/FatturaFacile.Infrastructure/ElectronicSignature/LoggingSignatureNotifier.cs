// <copyright file="LoggingSignatureNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ElectronicSignature;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.ElectronicSignature;

/// <summary>
/// Default <see cref="ISignatureNotifier"/>: no mail transport is configured, so the message is discarded and only the fact is
/// logged (never the address or the signing link).
/// </summary>
/// <param name="logger">The logger.</param>
public sealed partial class LoggingSignatureNotifier(ILogger<LoggingSignatureNotifier> logger) : ISignatureNotifier
{
    /// <inheritdoc/>
    public Task SendAsync(SignatureMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mail);
        LogDiscarded(logger, mail.Kind);
        return Task.CompletedTask;
    }

    [LoggerMessage(EventId = 8201, Level = LogLevel.Warning, Message = "No mail transport is configured: a signature message of kind {Kind} was not delivered")]
    private static partial void LogDiscarded(ILogger logger, string kind);
}
