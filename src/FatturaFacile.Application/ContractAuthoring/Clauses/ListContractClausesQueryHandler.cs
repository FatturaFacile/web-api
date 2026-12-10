// <copyright file="ListContractClausesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Handles <see cref="ListContractClausesQuery"/>.
/// </summary>
/// <param name="clauses">The clauses.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListContractClausesQueryHandler(IRepository<ContractClause> clauses, IGridQuery gridQuery)
    : IRequestHandler<ListContractClausesQuery, GridResult<ContractClauseDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ContractClauseDto>> Handle(ListContractClausesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<ContractClause> Narrow(IQueryable<ContractClause> query, ContractClauseFilter filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            var status = filter.Status;
            query = query.Where(c => c.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(filter.Category))
        {
            var category = filter.Category;
            query = query.Where(c => c.Category == category);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var text = filter.Search.Trim().ToLowerInvariant();
            query = query.Where(c => c.Code.ToLowerInvariant().Contains(text) || c.Title.ToLowerInvariant().Contains(text));
        }

        return query;
    }

    private async Task<GridResult<ContractClauseDto>> HandleCoreAsync(ListContractClausesQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(clauses.Query(), request.Filter).OrderBy(c => c.Code);
        var result = await gridQuery.ExecuteAsync(source, ContractClauseGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ContractClauseDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<ContractClauseDto>([.. page.Items.Select(ContractAuthoringPresenter.PresentClause)], page.Total, page.CurrentPage, page.PerPage));
    }
}
