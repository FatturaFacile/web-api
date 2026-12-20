// <copyright file="ListIntrastatDeclarationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Handles <see cref="ListIntrastatDeclarationsQuery"/>.</summary>
/// <param name="declarations">The declarations.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListIntrastatDeclarationsQueryHandler(IRepository<IntrastatDeclaration> declarations, IGridQuery gridQuery, IntrastatDeclarationPresenter presenter)
    : IRequestHandler<ListIntrastatDeclarationsQuery, GridResult<IntrastatDeclarationDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<IntrastatDeclarationDto>> Handle(ListIntrastatDeclarationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<IntrastatDeclarationDto>> HandleCoreAsync(ListIntrastatDeclarationsQuery request, CancellationToken cancellationToken)
    {
        var query = declarations.Query();
        if (!string.IsNullOrEmpty(request.Flow))
        {
            var flow = request.Flow;
            query = query.Where(d => d.Flow == flow);
        }

        if (request.Year is { } year)
        {
            query = query.Where(d => d.Year == year);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(d => d.Status == status);
        }

        var ordered = query.OrderByDescending(d => d.Year).ThenByDescending(d => d.Period).ThenByDescending(d => d.CreatedAt).ThenBy(d => d.Id);
        var result = await gridQuery.ExecuteAsync(ordered, IntrastatListings.Declarations, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(presenter.Present);
    }
}
