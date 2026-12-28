// <copyright file="ListCustomsShipmentRequestsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Handles <see cref="ListCustomsShipmentRequestsQuery"/>.</summary>
/// <param name="requests">The requests.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCustomsShipmentRequestsQueryHandler(IRepository<CustomsShipmentRequest> requests, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListCustomsShipmentRequestsQuery, GridResult<CustomsShipmentRequestDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CustomsShipmentRequestDto>> Handle(ListCustomsShipmentRequestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CustomsShipmentRequestDto>> HandleCoreAsync(ListCustomsShipmentRequestsQuery request, CancellationToken cancellationToken)
    {
        var status = request.Status;
        var query = requests.Query();
        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(r => r.Status == status);
        }

        var ordered = query.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id);
        var page = await gridQuery.ExecuteAsync(ordered, CustomsListings.ShipmentRequests, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(mapper.Map<CustomsShipmentRequestDto>);
    }
}
