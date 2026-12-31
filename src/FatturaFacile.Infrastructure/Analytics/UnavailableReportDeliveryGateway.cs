// <copyright file="UnavailableReportDeliveryGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Schedules;

namespace FatturaFacile.Infrastructure.Analytics;

/// <summary>
/// The default delivery gateway: the platform has no e-mail, Telegram, webhook or SFTP transport for reports, so every
/// delivery fails. Register a real <see cref="IReportDeliveryGateway"/> to enable them (the registration uses "TryAdd").
/// </summary>
public sealed class UnavailableReportDeliveryGateway : IReportDeliveryGateway
{
    /// <inheritdoc/>
    public Task SendAsync(ReportDelivery delivery, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(delivery);
        throw new NotSupportedException($"No transport is configured for the {delivery.Channel} channel.");
    }
}
