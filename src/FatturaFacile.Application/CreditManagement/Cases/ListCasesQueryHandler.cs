// <copyright file="ListCasesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>Handles <see cref="ListCasesQuery"/>.</summary>
/// <param name="cases">The cases.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class ListCasesQueryHandler(IRepository<CreditCollectionCase> cases, IGridQuery gridQuery, CollectionCasePresenter presenter)
    : IRequestHandler<ListCasesQuery, GridResult<CollectionCaseDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CollectionCaseDto>> Handle(ListCasesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CollectionCaseDto>> HandleCoreAsync(ListCasesQuery request, CancellationToken cancellationToken)
    {
        var query = cases.Query();
        if (request.Status is { Length: > 0 } status)
        {
            query = query.Where(c => c.Status == status);
        }

        if (Guid.TryParse(request.CustomerId, out var customer))
        {
            query = query.Where(c => c.CustomerId == customer);
        }

        if (Guid.TryParse(request.CollectorId, out var collector))
        {
            query = query.Where(c => c.CollectorId == collector);
        }

        if (request.Priority is { Length: > 0 } priority)
        {
            query = query.Where(c => c.Priority == priority);
        }

        var ordered = query.OrderByDescending(c => c.OpenedOn).ThenByDescending(c => c.CaseNumber);
        var result = await gridQuery.ExecuteAsync(ordered, CaseGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<CollectionCaseDto>(values);
        }

        var page = result.Page!;
        var items = await presenter.ListAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<CollectionCaseDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
