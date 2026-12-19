// <copyright file="ListPrintTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Handles <see cref="ListPrintTemplatesQuery"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListPrintTemplatesQueryHandler(IRepository<PrintDocumentTemplate> templates, IGridQuery gridQuery, PrintTemplatePresenter presenter)
    : IRequestHandler<ListPrintTemplatesQuery, GridResult<PrintTemplateSummaryDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PrintTemplateSummaryDto>> Handle(ListPrintTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<PrintDocumentTemplate> Filtered(IQueryable<PrintDocumentTemplate> source, PrintTemplateFilter filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.DocumentType))
        {
            var type = filter.DocumentType;
            source = source.Where(t => t.DocumentType == type);
        }

        if (!string.IsNullOrWhiteSpace(filter.PageSize))
        {
            var size = filter.PageSize;
            source = source.Where(t => t.PageSize == size);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var needle = filter.Search.Trim().ToLowerInvariant();
            source = source.Where(t => t.Name.ToLowerInvariant().Contains(needle) || (t.Description != null && t.Description.ToLowerInvariant().Contains(needle)));
        }

        return source;
    }

    private async Task<GridResult<PrintTemplateSummaryDto>> HandleCoreAsync(ListPrintTemplatesQuery request, CancellationToken cancellationToken)
    {
        var source = Filtered(templates.Query(), request.Filter).OrderByDescending(t => t.IsDefaultForTenant).ThenBy(t => t.Name);
        var result = await gridQuery.ExecuteAsync(source, PrintTemplateColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PrintTemplateSummaryDto>(values);
        }

        var page = result.Page!;
        var items = new List<PrintTemplateSummaryDto>();
        foreach (var template in page.Items)
        {
            items.Add(await presenter.SummaryAsync(template, cancellationToken).ConfigureAwait(false));
        }

        return GridResult.FromPage(new GridPagedResult<PrintTemplateSummaryDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
