// <copyright file="ListEbillBillersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Handles <see cref="ListEbillBillersQuery"/>.</summary>
/// <param name="billers">The biller profiles.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListEbillBillersQueryHandler(IRepository<EbillBillerProfile> billers, IGridQuery gridQuery, EbillBillerPresenter presenter)
    : IRequestHandler<ListEbillBillersQuery, GridResult<EbillBillerDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<EbillBillerDto>> Handle(ListEbillBillersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<EbillBillerDto>> HandleCoreAsync(ListEbillBillersQuery request, CancellationToken cancellationToken)
    {
        var ordered = billers.Query().OrderByDescending(b => b.CreatedAt).ThenBy(b => b.Id);
        var result = await gridQuery.ExecuteAsync(ordered, EbillHubListings.Billers, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var presented = result.Page is { } page
            ? await presenter.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false)
            : new Dictionary<Guid, EbillBillerDto>();
        return result.Map(p => presented[p.Id]);
    }
}
