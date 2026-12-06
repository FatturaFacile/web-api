// <copyright file="LoggingRfqNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.Procurement;

/// <summary>
/// The RFQ notifier used until a mail transport is configured: it records that a notice was due, and never the portal token.
/// </summary>
/// <param name="logger">The logger.</param>
public sealed partial class LoggingRfqNotifier(ILogger<LoggingRfqNotifier> logger) : IRfqNotifier
{
    /// <inheritdoc/>
    public Task NotifyAsync(RfqNotice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        Notified(logger, notice.Kind, notice.RfqId, notice.SupplierId, notice.Locale);
        return Task.CompletedTask;
    }

    [LoggerMessage(EventId = 2100, Level = LogLevel.Information, Message = "RFQ notice {Kind} for RFQ {RfqId} to supplier {SupplierId} ({Locale}) is due; no mail transport is configured")]
    private static partial void Notified(ILogger logger, RfqNoticeKind kind, Guid rfqId, Guid supplierId, string locale);
}
