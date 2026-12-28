// <copyright file="RetryNotificationDeliveryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="RetryNotificationDeliveryCommand"/>.</summary>
/// <param name="user">The caller.</param>
/// <param name="deliveries">The register.</param>
/// <param name="sender">The sender.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RetryNotificationDeliveryCommandHandler(NotificationUser user, IRepository<NotificationDelivery> deliveries, NotificationChannelSender sender, IMapper mapper) : IRequestHandler<RetryNotificationDeliveryCommand, NotificationDeliveryDto>
{
    /// <inheritdoc/>
    public Task<NotificationDeliveryDto> Handle(RetryNotificationDeliveryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NotificationDeliveryDto> HandleCoreAsync(RetryNotificationDeliveryCommand request, CancellationToken cancellationToken)
    {
        var userId = user.RequireId();
        var delivery = await deliveries.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (delivery is null || delivery.UserId != userId)
        {
            throw EntityNotFoundException.For("Delivery", request.Id.ToString());
        }

        if (!string.Equals(delivery.Status, NotificationDeliveryStatuses.Failed, StringComparison.Ordinal))
        {
            throw new FieldRuleViolationException("delivery_not_failed", "status", "Only failed deliveries can be retried.");
        }

        await sender.SendAsync([delivery], delivery.Title, delivery.Body, cancellationToken).ConfigureAwait(false);
        return mapper.Map<NotificationDeliveryDto>(delivery);
    }
}
