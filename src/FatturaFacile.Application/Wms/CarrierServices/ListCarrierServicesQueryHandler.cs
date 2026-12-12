// <copyright file="ListCarrierServicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// Handles <see cref="ListCarrierServicesQuery"/>.
/// </summary>
/// <param name="services">The carrier services.</param>
/// <param name="reader">The service presenter.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListCarrierServicesQueryHandler(IRepository<CarrierService> services, CarrierServiceReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListCarrierServicesQuery, GridResult<CarrierServiceDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CarrierServiceDto>> Handle(ListCarrierServicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<CarrierService> Narrow(IQueryable<CarrierService> query, ListCarrierServicesQuery request)
    {
        if (Guid.TryParse(request.ShippingCarrierId, out var carrierId))
        {
            query = query.Where(s => s.ShippingCarrierId == carrierId);
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            var term = request.Search.ToUpperInvariant();
            query = query.Where(s => s.Code.ToUpperInvariant().Contains(term) || s.Name.ToUpperInvariant().Contains(term));
        }

        return query;
    }

    private async Task<GridResult<CarrierServiceDto>> HandleCoreAsync(ListCarrierServicesQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(services.Query(), request).OrderBy(s => s.Code).ThenBy(s => s.Id);
        var result = await gridQuery.ExecuteAsync(source, CarrierServiceGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<CarrierServiceDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<CarrierServiceDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
