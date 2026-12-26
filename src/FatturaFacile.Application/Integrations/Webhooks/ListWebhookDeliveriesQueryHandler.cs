// <copyright file="ListWebhookDeliveriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Handles <see cref="ListWebhookDeliveriesQuery"/>.</summary>
/// <param name="deliveries">The deliveries.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListWebhookDeliveriesQueryHandler(IRepository<WebhookDelivery> deliveries, IGridQuery grid, IMapper mapper)
    : IRequestHandler<ListWebhookDeliveriesQuery, GridResult<WebhookDeliveryDto>>
{
    private static readonly GridColumnMap<WebhookDelivery> Columns = new GridColumnMap<WebhookDelivery>()
        .Add("id", d => d.Id)
        .Add("event_name", d => d.EventName)
        .Add("status", d => d.Status)
        .Add("attempts", d => d.Attempts)
        .Add("is_test", d => d.IsTest)
        .Add("last_response_code", d => d.LastResponseCode)
        .Add("delivered_at", d => d.DeliveredAt)
        .Add("created_at", d => d.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<WebhookDeliveryDto>> Handle(ListWebhookDeliveriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<WebhookDeliveryDto>> HandleCoreAsync(ListWebhookDeliveriesQuery request, CancellationToken cancellationToken)
    {
        var source = deliveries.Query();
        if (Guid.TryParse(request.EndpointId, out var endpoint))
        {
            source = source.Where(d => d.WebhookEndpointId == endpoint);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            source = source.Where(d => d.Status == request.Status);
        }

        if (!string.IsNullOrEmpty(request.EventName))
        {
            source = source.Where(d => d.EventName == request.EventName);
        }

        var ordered = source.OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id);
        var result = await grid.ExecuteAsync(ordered, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<WebhookDeliveryDto>(result.Values!);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<WebhookDeliveryDto>([.. page.Items.Select(mapper.Map<WebhookDeliveryDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
