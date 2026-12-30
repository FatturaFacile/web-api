// <copyright file="ListNotificationDeliveriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="ListNotificationDeliveriesQuery"/>.</summary>
/// <param name="user">The caller.</param>
/// <param name="deliveries">The register.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListNotificationDeliveriesQueryHandler(NotificationUser user, IRepository<NotificationDelivery> deliveries, IQueryExecutor executor, IMapper mapper) : IRequestHandler<ListNotificationDeliveriesQuery, GridPagedResult<NotificationDeliveryDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<NotificationDeliveryDto>> Handle(ListNotificationDeliveriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<NotificationDeliveryDto>> HandleCoreAsync(ListNotificationDeliveriesQuery request, CancellationToken cancellationToken)
    {
        var userId = user.RequireId();
        var page = request.Page ?? 1;
        var perPage = request.PerPage ?? GridRequest.DefaultPerPage;
        var (status, channel, category, eventKey) = (request.Status, request.Channel, request.Category, request.EventKey);
        var query = deliveries.Query()
            .Where(d => d.UserId == userId)
            .Where(d => status == null || d.Status == status)
            .Where(d => channel == null || d.Channel == channel)
            .Where(d => category == null || d.Category == category)
            .Where(d => eventKey == null || d.EventKey == eventKey);
        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(query.OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id).Skip((page - 1) * perPage).Take(perPage), cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<NotificationDeliveryDto>([.. rows.Select(mapper.Map<NotificationDeliveryDto>)], total, page, perPage);
    }
}
