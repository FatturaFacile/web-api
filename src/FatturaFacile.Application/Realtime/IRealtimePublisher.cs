// <copyright file="IRealtimePublisher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Realtime;

/// <summary>
/// Port that pushes events to the connected SPA clients. Fire-and-forget by nature: clients that are offline refetch on load.
/// </summary>
public interface IRealtimePublisher
{
    /// <summary>
    /// Tells every connection of a user that the notifications changed.
    /// </summary>
    /// <param name="userId">The recipient user.</param>
    /// <param name="payload">The event payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the event is handed to the transport.</returns>
    public Task PublishNotificationsChangedAsync(Guid userId, NotificationsChangedEvent payload, CancellationToken cancellationToken = default);

    /// <summary>
    /// Tells every connection of a tenant that translations changed.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="payload">The event payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the event is handed to the transport.</returns>
    public Task PublishTranslationsUpdatedAsync(Guid tenantId, TranslationsUpdatedEvent payload, CancellationToken cancellationToken = default);

    /// <summary>
    /// Tells every connection of a tenant that the sales pipeline board changed.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="payload">The event payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the event is handed to the transport.</returns>
    public Task PublishSalesPipelineChangedAsync(Guid tenantId, SalesPipelineChangedEvent payload, CancellationToken cancellationToken = default);

    /// <summary>
    /// Tells every connection of a tenant that an OCR inbox document changed state.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="payload">The event payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the event is handed to the transport.</returns>
    public Task PublishOcrInboxChangedAsync(Guid tenantId, OcrInboxChangedEvent payload, CancellationToken cancellationToken = default);
}
