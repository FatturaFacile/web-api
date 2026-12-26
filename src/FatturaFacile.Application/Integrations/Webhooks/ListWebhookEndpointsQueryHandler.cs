// <copyright file="ListWebhookEndpointsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Handles <see cref="ListWebhookEndpointsQuery"/>, newest first.</summary>
/// <param name="endpoints">The endpoints.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListWebhookEndpointsQueryHandler(IRepository<WebhookEndpoint> endpoints, IGridQuery grid, IMapper mapper)
    : IRequestHandler<ListWebhookEndpointsQuery, GridResult<WebhookEndpointDto>>
{
    private static readonly GridColumnMap<WebhookEndpoint> Columns = new GridColumnMap<WebhookEndpoint>()
        .Add("id", e => e.Id)
        .Add("name", e => e.Name)
        .Add("url", e => e.Url)
        .Add("status", e => e.Status)
        .Add("consecutive_failures", e => e.ConsecutiveFailures)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<WebhookEndpointDto>> Handle(ListWebhookEndpointsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<WebhookEndpointDto>> HandleCoreAsync(ListWebhookEndpointsQuery request, CancellationToken cancellationToken)
    {
        var source = endpoints.Query().OrderByDescending(e => e.CreatedAt).ThenByDescending(e => e.Id);
        var result = await grid.ExecuteAsync(source, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<WebhookEndpointDto>(result.Values!);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<WebhookEndpointDto>([.. page.Items.Select(mapper.Map<WebhookEndpointDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
