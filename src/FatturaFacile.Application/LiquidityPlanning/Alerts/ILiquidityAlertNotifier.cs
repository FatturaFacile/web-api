// <copyright file="ILiquidityAlertNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Alerts;

/// <summary>
/// Delivers the notifications of the liquidity alerts: the dashboard notice and the queued mail of the Laravel "TenantNotifier" and
/// "LiquidityAlertMail". A transport that fails must not fail the evaluation: the alert is stored by then.
/// </summary>
public interface ILiquidityAlertNotifier
{
    /// <summary>Delivers one notification.</summary>
    /// <param name="notice">The notification.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the notification is handed to the transport.</returns>
    public Task NotifyAsync(LiquidityAlertNotice notice, CancellationToken cancellationToken);
}
