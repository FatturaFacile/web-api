// <copyright file="LoggingDunningNoticeTransport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Dispatch;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.DebtCollection;

/// <summary>
/// Stands in until the communication drivers (e-mail, SMS, WhatsApp) and the certified mailbox (PEC) of the company are connected: it logs
/// the message and reports the delivery as failed, so a notice is never recorded as sent when nothing went out and can be sent again.
/// </summary>
/// <param name="logger">The logger.</param>
public sealed partial class LoggingDunningNoticeTransport(ILogger<LoggingDunningNoticeTransport> logger) : IDunningNoticeTransport
{
    /// <summary>The error stored on a notice that could not be delivered.</summary>
    public const string NotConfigured = "No delivery transport is configured for this channel.";

    /// <inheritdoc/>
    public Task<DunningDeliveryResult> DeliverAsync(DunningDelivery delivery, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(delivery);
        Skipped(logger, delivery.NoticeId, delivery.Channel, delivery.Locale);
        return Task.FromResult(DunningDeliveryResult.Failed(NotConfigured));
    }

    [LoggerMessage(EventId = 2200, Level = LogLevel.Warning, Message = "Dunning notice {NoticeId} on channel {Channel} ({Locale}) was not delivered: no transport is configured")]
    private static partial void Skipped(ILogger logger, Guid noticeId, string channel, string locale);
}
