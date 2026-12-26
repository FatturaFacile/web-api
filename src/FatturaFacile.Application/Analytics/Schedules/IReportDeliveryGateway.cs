// <copyright file="IReportDeliveryGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>
/// Sends a report outside the application (e-mail, Telegram, webhook, SFTP). Implementations must refuse hosts of the
/// private network for webhook and SFTP targets.
/// </summary>
public interface IReportDeliveryGateway
{
    /// <summary>Delivers a report.</summary>
    /// <param name="delivery">What to deliver.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the transport accepted the report.</returns>
    public Task SendAsync(ReportDelivery delivery, CancellationToken cancellationToken);
}
