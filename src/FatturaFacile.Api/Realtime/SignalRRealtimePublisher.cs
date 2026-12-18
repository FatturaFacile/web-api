// <copyright file="SignalRRealtimePublisher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Realtime;
using Microsoft.AspNetCore.SignalR;

namespace FatturaFacile.Api.Realtime;

/// <summary>
/// <see cref="IRealtimePublisher"/> over SignalR: sends each event to the tenant or user group of <see cref="RealtimeHub"/>.
/// </summary>
/// <param name="hub">The hub context.</param>
public sealed class SignalRRealtimePublisher(IHubContext<RealtimeHub> hub) : IRealtimePublisher
{
    /// <inheritdoc/>
    public Task PublishNotificationsChangedAsync(Guid userId, NotificationsChangedEvent payload, CancellationToken cancellationToken = default) =>
        SendAsync(RealtimeGroups.User(userId), RealtimeEventNames.NotificationsChanged, payload, cancellationToken);

    /// <inheritdoc/>
    public Task PublishTranslationsUpdatedAsync(Guid tenantId, TranslationsUpdatedEvent payload, CancellationToken cancellationToken = default) =>
        SendAsync(RealtimeGroups.Tenant(tenantId), RealtimeEventNames.TranslationsUpdated, payload, cancellationToken);

    /// <inheritdoc/>
    public Task PublishSalesPipelineChangedAsync(Guid tenantId, SalesPipelineChangedEvent payload, CancellationToken cancellationToken = default) =>
        SendAsync(RealtimeGroups.Tenant(tenantId), RealtimeEventNames.SalesPipelineChanged, payload, cancellationToken);

    /// <inheritdoc/>
    public Task PublishOcrInboxChangedAsync(Guid tenantId, OcrInboxChangedEvent payload, CancellationToken cancellationToken = default) =>
        SendAsync(RealtimeGroups.Tenant(tenantId), RealtimeEventNames.OcrInboxChanged, payload, cancellationToken);

    private Task SendAsync(string group, string method, object payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return hub.Clients.Group(group).SendAsync(method, payload, cancellationToken);
    }
}
