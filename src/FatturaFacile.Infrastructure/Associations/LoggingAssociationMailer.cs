// <copyright file="LoggingAssociationMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.Associations;

/// <summary>The default mailer while no mail transport is configured: it only logs that a notice was dropped.</summary>
/// <param name="logger">The logger.</param>
public sealed partial class LoggingAssociationMailer(ILogger<LoggingAssociationMailer> logger) : IAssociationMailer
{
    /// <inheritdoc/>
    public Task SendAsync(string recipient, string subject, string line, CancellationToken cancellationToken)
    {
        LogNoticeDiscarded(logger);
        return Task.CompletedTask;
    }

    [LoggerMessage(EventId = 4251, Level = LogLevel.Warning, Message = "No mail transport is configured: an association notice was not delivered")]
    private static partial void LogNoticeDiscarded(ILogger logger);
}
