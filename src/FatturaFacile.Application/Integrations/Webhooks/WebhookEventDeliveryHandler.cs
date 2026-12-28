// <copyright file="WebhookEventDeliveryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>
/// Turns an ERP event into one delivery per active endpoint that subscribed to it. The endpoints are those of the tenant
/// of the event; a failure never breaks the business operation and the payload is never logged.
/// </summary>
/// <param name="endpoints">The endpoints.</param>
/// <param name="deliveries">The deliveries.</param>
/// <param name="factory">The delivery factory.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="logger">The logger.</param>
public sealed partial class WebhookEventDeliveryHandler(
    IRepository<WebhookEndpoint> endpoints,
    IRepository<WebhookDelivery> deliveries,
    WebhookDeliveryFactory factory,
    IUnitOfWork unitOfWork,
    ILogger<WebhookEventDeliveryHandler> logger)
    : INotificationHandler<AcademyErpEventNotification>
{
    /// <inheritdoc/>
    public Task Handle(AcademyErpEventNotification notification, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notification);
        return HandleCoreAsync(notification, cancellationToken);
    }

    [LoggerMessage(EventId = 2901, Level = LogLevel.Error, Message = "Webhook deliveries could not be created for the event {EventName}")]
    private static partial void LogFailure(ILogger logger, Exception exception, string eventName);

    private static Dictionary<string, object?> DataOf(WebhookEventDefinition definition, JsonElement payload) =>
        definition.DataFields.ToDictionary(
            f => f.Key,
            f => payload.TryGetProperty(f.Value.Source, out var value) ? (object?)value.Clone() : null,
            StringComparer.Ordinal);

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A webhook must not break the business operation; the failure is logged.")]
    private async Task HandleCoreAsync(AcademyErpEventNotification notification, CancellationToken cancellationToken)
    {
        if (WebhookEventCatalog.Find(notification.EventName) is not { } definition)
        {
            return;
        }

        try
        {
            var active = await endpoints.ListAsync(
                e => e.TenantId == notification.TenantId && e.Status == WebhookEndpointStatuses.Active,
                cancellationToken).ConfigureAwait(false);
            var subscribed = active.Where(e => e.Events.Contains(definition.Name, StringComparer.Ordinal)).ToList();
            if (subscribed.Count == 0)
            {
                return;
            }

            var data = DataOf(definition, notification.Payload);
            var eventId = Guid.CreateVersion7();
            foreach (var endpoint in subscribed)
            {
                await deliveries.AddAsync(factory.Create(endpoint, eventId, definition.Name, data), cancellationToken).ConfigureAwait(false);
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogFailure(logger, exception, definition.Name);
        }
    }
}
