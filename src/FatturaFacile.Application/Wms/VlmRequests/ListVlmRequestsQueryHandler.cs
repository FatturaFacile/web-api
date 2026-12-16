// <copyright file="ListVlmRequestsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// Handles <see cref="ListVlmRequestsQuery"/>.
/// </summary>
/// <param name="requests">The requests.</param>
/// <param name="reader">The presenter.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListVlmRequestsQueryHandler(IRepository<VlmRequest> requests, VlmRequestReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListVlmRequestsQuery, GridResult<VlmRequestDto>>
{
    /// <inheritdoc />
    public Task<GridResult<VlmRequestDto>> Handle(ListVlmRequestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<VlmRequest> Narrow(IQueryable<VlmRequest> query, ListVlmRequestsQuery request)
    {
        if (Guid.TryParse(request.VlmDeviceId, out var deviceId))
        {
            query = query.Where(r => r.VlmDeviceId == deviceId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(r => r.Status == status);
        }

        if (!string.IsNullOrEmpty(request.RequestType))
        {
            var type = request.RequestType;
            query = query.Where(r => r.RequestType == type);
        }

        if (Guid.TryParse(request.PickingTaskId, out var taskId))
        {
            query = query.Where(r => r.PickingTaskId == taskId);
        }

        return query;
    }

    private async Task<GridResult<VlmRequestDto>> HandleCoreAsync(ListVlmRequestsQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(requests.Query(), request).OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id);
        var result = await gridQuery.ExecuteAsync(source, VlmRequestGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<VlmRequestDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<VlmRequestDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
