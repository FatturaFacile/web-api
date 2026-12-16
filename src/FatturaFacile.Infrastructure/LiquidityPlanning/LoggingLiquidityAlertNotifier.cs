// <copyright file="LoggingLiquidityAlertNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Alerts;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.LiquidityPlanning;

/// <summary>
/// The liquidity alert notifier used until a notification centre and a mail transport are configured: it records that a notification
/// was due, never its text.
/// </summary>
/// <param name="logger">The logger.</param>
public sealed partial class LoggingLiquidityAlertNotifier(ILogger<LoggingLiquidityAlertNotifier> logger) : ILiquidityAlertNotifier
{
    /// <inheritdoc/>
    public Task NotifyAsync(LiquidityAlertNotice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        Notified(logger, notice.AlertId, notice.TenantId, notice.Severity, notice.EmailEnabled, notice.Recipients.Count);
        return Task.CompletedTask;
    }

    [LoggerMessage(EventId = 2200, Level = LogLevel.Information, Message = "Liquidity alert {AlertId} of tenant {TenantId} ({Severity}) is due for notification (mail {EmailEnabled}, {Recipients} explicit recipients); no notification transport is configured")]
    private static partial void Notified(ILogger logger, Guid alertId, Guid? tenantId, string severity, bool emailEnabled, int recipients);
}
