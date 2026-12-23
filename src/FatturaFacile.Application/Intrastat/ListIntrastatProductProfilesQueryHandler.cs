// <copyright file="ListIntrastatProductProfilesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Handles <see cref="ListIntrastatProductProfilesQuery"/>.</summary>
/// <param name="profiles">The profiles.</param>
/// <param name="products">The products.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListIntrastatProductProfilesQueryHandler(
    IRepository<IntrastatProductProfile> profiles,
    IRepository<CatalogProduct> products,
    IGridQuery gridQuery,
    IntrastatProductProfilePresenter presenter)
    : IRequestHandler<ListIntrastatProductProfilesQuery, GridResult<IntrastatProductProfileDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<IntrastatProductProfileDto>> Handle(ListIntrastatProductProfilesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<IntrastatProductProfileDto>> HandleCoreAsync(ListIntrastatProductProfilesQuery request, CancellationToken cancellationToken)
    {
        var names = products.Query();
        var ordered = profiles.Query().OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Id);
        var result = await gridQuery.ExecuteAsync(
            ordered,
            IntrastatListings.ProductProfiles,
            request.Grid,
            page => page.Select(p => new IntrastatProductProfileRow(p, names.Where(n => n.Id == p.ProductId).Select(n => n.Name).FirstOrDefault())),
            cancellationToken).ConfigureAwait(false);
        return result.Map(presenter.Present);
    }
}
