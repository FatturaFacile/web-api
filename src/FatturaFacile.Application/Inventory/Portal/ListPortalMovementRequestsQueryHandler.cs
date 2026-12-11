// <copyright file="ListPortalMovementRequestsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Portal;

/// <summary>
/// Handles <see cref="ListPortalMovementRequestsQuery"/> (the legacy "PortalMovementRequestController::index").
/// </summary>
/// <param name="requests">The movement requests.</param>
/// <param name="gridQuery">The grid query executor.</param>
public sealed class ListPortalMovementRequestsQueryHandler(IRepository<PortalMovementRequest> requests, IGridQuery gridQuery)
    : IRequestHandler<ListPortalMovementRequestsQuery, GridResult<PortalMovementRequestDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PortalMovementRequestDto>> Handle(ListPortalMovementRequestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PortalMovementRequestDto>> HandleCoreAsync(ListPortalMovementRequestsQuery request, CancellationToken cancellationToken)
    {
        var query = requests.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(r => r.Status == status);
        }

        var ordered = query.OrderBy(r => r.CreatedAt).ThenBy(r => r.Id);
        var page = await gridQuery.ExecuteAsync(ordered, PortalMovementRequestListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(PortalMovementRequestDto.From);
    }
}
