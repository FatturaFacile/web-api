// <copyright file="LoggingSmsSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Factors;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.Iam.Challenge;

/// <summary>
/// Default <see cref="ISmsSender"/>: no carrier is configured, so the message is discarded and only the fact is
/// logged (never the number or the code).
/// </summary>
/// <param name="logger">The logger.</param>
public sealed partial class LoggingSmsSender(ILogger<LoggingSmsSender> logger) : ISmsSender
{
    /// <inheritdoc/>
    public Task SendAsync(string phoneNumber, string message, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);
        ArgumentNullException.ThrowIfNull(message);
        LogDiscarded(logger);
        return Task.CompletedTask;
    }

    [LoggerMessage(EventId = 4101, Level = LogLevel.Warning, Message = "No SMS transport is configured: a verification message was not delivered")]
    private static partial void LogDiscarded(ILogger logger);
}
