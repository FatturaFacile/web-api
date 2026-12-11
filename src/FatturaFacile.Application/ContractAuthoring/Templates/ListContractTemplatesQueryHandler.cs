// <copyright file="ListContractTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Templates;

/// <summary>
/// Handles <see cref="ListContractTemplatesQuery"/>.
/// </summary>
/// <param name="templates">The templates.</param>
/// <param name="book">The template book.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListContractTemplatesQueryHandler(IRepository<ContractTemplate> templates, ContractTemplateBook book, IGridQuery gridQuery)
    : IRequestHandler<ListContractTemplatesQuery, GridResult<ContractTemplateDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ContractTemplateDto>> Handle(ListContractTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<ContractTemplate> Narrow(IQueryable<ContractTemplate> query, ContractTemplateFilter filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            var status = filter.Status;
            query = query.Where(t => t.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(filter.ContractKind))
        {
            var kind = filter.ContractKind;
            query = query.Where(t => t.ContractKind == kind);
        }

        return query;
    }

    private async Task<GridResult<ContractTemplateDto>> HandleCoreAsync(ListContractTemplatesQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(templates.Query(), request.Filter).OrderBy(t => t.Name);
        var result = await gridQuery.ExecuteAsync(source, ContractTemplateGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ContractTemplateDto>(values);
        }

        var page = result.Page!;
        var items = await book.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<ContractTemplateDto>([.. items], page.Total, page.CurrentPage, page.PerPage));
    }
}
