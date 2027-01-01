// <copyright file="LoggingRequisitionApprovalMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.Buying;

/// <summary>
/// The default <see cref="IRequisitionApprovalMailer"/>: there is no installation mail transport, so nothing is sent. The
/// links are secrets and are not logged.
/// </summary>
/// <param name="logger">The logger.</param>
public sealed partial class LoggingRequisitionApprovalMailer(ILogger<LoggingRequisitionApprovalMailer> logger) : IRequisitionApprovalMailer
{
    /// <inheritdoc/>
    public Task SendAsync(RequisitionApprovalMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mail);
        LogDiscarded(logger, mail.Subject);
        return Task.CompletedTask;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "No mail transport is configured: the approval request \"{Subject}\" was not delivered by email")]
    private static partial void LogDiscarded(ILogger logger, string subject);
}
