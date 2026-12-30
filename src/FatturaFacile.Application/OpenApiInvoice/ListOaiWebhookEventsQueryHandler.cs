// <copyright file="ListOaiWebhookEventsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="ListOaiWebhookEventsQuery"/>.</summary>
/// <param name="events">The callbacks.</param>
/// <param name="store">The rows of the company.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListOaiWebhookEventsQueryHandler(IRepository<OaiWebhookEvent> events, OaiStore store, IGridQuery grid, IMapper mapper)
    : IRequestHandler<ListOaiWebhookEventsQuery, GridResult<OaiWebhookEventDto>>
{
    private static readonly GridColumnMap<OaiWebhookEvent> Columns = new GridColumnMap<OaiWebhookEvent>()
        .Add("id", e => e.Id)
        .Add("event", e => e.Event)
        .Add("resource", e => e.Resource)
        .Add("status", e => e.Status)
        .Add("attempts", e => e.Attempts)
        .Add("received_at", e => e.ReceivedAt);

    /// <inheritdoc/>
    public Task<GridResult<OaiWebhookEventDto>> Handle(ListOaiWebhookEventsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<OaiWebhookEventDto>> HandleCoreAsync(ListOaiWebhookEventsQuery request, CancellationToken cancellationToken)
    {
        var company = store.CompanyId;
        var source = events.Query().Where(e => e.CompanyId == company);
        if (request.Status is { } status)
        {
            source = source.Where(e => e.Status == status);
        }

        if (request.Event is { } name)
        {
            source = source.Where(e => e.Event == name);
        }

        var ordered = source.OrderByDescending(e => e.ReceivedAt).ThenByDescending(e => e.Id);
        var result = await grid.ExecuteAsync(ordered, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<OaiWebhookEventDto>(result.Values!);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<OaiWebhookEventDto>([.. page.Items.Select(mapper.Map<OaiWebhookEventDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
