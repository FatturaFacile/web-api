// <copyright file="ListConsortiaQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The list consortia query handler.</summary>
/// <param name="consortia">The consortia.</param>
/// <param name="views">The views.</param>
public sealed class ListConsortiaQueryHandler(IRepository<PurchasingConsortium> consortia, ConsortiumViews views)
    : IRequestHandler<ListConsortiaQuery, GridPagedResult<ConsortiumDto>>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<GridPagedResult<ConsortiumDto>> Handle(ListConsortiaQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<ConsortiumDto>> HandleCoreAsync(ListConsortiaQuery request, CancellationToken cancellationToken)
    {
        var rows = await consortia.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var page = OptimizationPaging.Of<PurchasingConsortium>([.. rows.OrderByDescending(c => c.CreatedAt).ThenBy(c => c.Id)], request.Page, request.PerPage);
        var mapped = new List<ConsortiumDto>();
        foreach (var consortium in page.Items)
        {
            mapped.Add(await views.ConsortiumAsync(consortium, withPriceBreaks: false, cancellationToken).ConfigureAwait(false));
        }

        return new GridPagedResult<ConsortiumDto>(mapped, page.Total, page.CurrentPage, page.PerPage);
    }
}
