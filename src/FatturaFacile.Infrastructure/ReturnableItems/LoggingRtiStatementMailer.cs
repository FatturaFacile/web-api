// <copyright file="LoggingRtiStatementMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ReturnableItems;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.ReturnableItems;

/// <summary>Stands in for a mail transport: nothing is delivered, and the caller is told so.</summary>
/// <param name="logger">The logger.</param>
public sealed partial class LoggingRtiStatementMailer(ILogger<LoggingRtiStatementMailer> logger) : IRtiStatementMailer
{
    /// <inheritdoc/>
    public Task<bool> SendAsync(string recipient, string subject, string body, byte[] pdf, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(pdf);
        LogNotSent(logger, pdf.Length);
        return Task.FromResult(false);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "No mail transport is configured: a returnable items statement of {Bytes} bytes was not sent.")]
    private static partial void LogNotSent(ILogger logger, int bytes);
}
