// <copyright file="ListPromisesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Promises;

/// <summary>Handles <see cref="ListPromisesQuery"/>.</summary>
/// <param name="promises">The promises to pay.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPromisesQueryHandler(IRepository<CreditPromiseToPay> promises, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListPromisesQuery, GridResult<PromiseToPayDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PromiseToPayDto>> Handle(ListPromisesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PromiseToPayDto>> HandleCoreAsync(ListPromisesQuery request, CancellationToken cancellationToken)
    {
        var query = promises.Query();
        if (Guid.TryParse(request.CaseId, out var caseId))
        {
            query = query.Where(p => p.CaseId == caseId);
        }

        if (request.Status is { Length: > 0 } status)
        {
            query = query.Where(p => p.Status == status);
        }

        var ordered = query.OrderBy(p => p.PromisedOn).ThenBy(p => p.Id);
        var result = await gridQuery.ExecuteAsync(ordered, PromiseGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PromiseToPayDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<PromiseToPayDto>(mapper.Map<List<PromiseToPayDto>>(page.Items), page.Total, page.CurrentPage, page.PerPage));
    }
}
