// <copyright file="LoggingOrderProposalNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.SupplierPortals;

/// <summary>Writes the notices about change proposals to the log when no mail server is configured.</summary>
/// <param name="logger">The log.</param>
public sealed partial class LoggingOrderProposalNotifier(ILogger<LoggingOrderProposalNotifier> logger) : IOrderProposalNotifier
{
    /// <inheritdoc/>
    public Task NotifyAsync(OrderProposalNotice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        Noticed(logger, notice.ProposalId, notice.Status);
        return Task.CompletedTask;
    }

    [LoggerMessage(EventId = 2821, Level = LogLevel.Information, Message = "Change proposal {ProposalId} is {Status}; no mail server is configured")]
    private static partial void Noticed(ILogger logger, Guid proposalId, string status);
}
