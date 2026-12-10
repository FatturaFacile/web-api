// <copyright file="ListClmClauseTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Clm.ClauseTemplates;

/// <summary>
/// Handles <see cref="ListClmClauseTemplatesQuery"/>: the tenant filter shows the templates of the company and the global
/// ones, ordered by position and code.
/// </summary>
/// <param name="templates">The clause templates.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListClmClauseTemplatesQueryHandler(IRepository<ClmClauseTemplate> templates, IGridQuery gridQuery)
    : IRequestHandler<ListClmClauseTemplatesQuery, GridResult<ClmClauseTemplateDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ClmClauseTemplateDto>> Handle(ListClmClauseTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<ClmClauseTemplate> Narrow(IQueryable<ClmClauseTemplate> query, ClmClauseTemplateFilter filter)
    {
        if (filter.ActiveOnly)
        {
            query = query.Where(t => t.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(filter.Category))
        {
            var category = filter.Category;
            query = query.Where(t => t.Category == category);
        }

        if (!string.IsNullOrWhiteSpace(filter.GoverningLaw))
        {
            var law = filter.GoverningLaw;
            query = query.Where(t => t.GoverningLaw == law);
        }

        if (filter.IsOnerousArt1341 is { } onerous)
        {
            query = query.Where(t => t.IsOnerousArt1341 == onerous);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var text = filter.Search.Trim().ToLowerInvariant();
            query = query.Where(t => t.Code.ToLowerInvariant().Contains(text) || t.Title.ToLowerInvariant().Contains(text));
        }

        return query;
    }

    private async Task<GridResult<ClmClauseTemplateDto>> HandleCoreAsync(ListClmClauseTemplatesQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(templates.Query(), request.Filter).OrderBy(t => t.SortOrder).ThenBy(t => t.Code);
        var result = await gridQuery.ExecuteAsync(source, ClmClauseTemplateGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ClmClauseTemplateDto>(values);
        }

        var page = result.Page!;
        var locale = ClmJson.CurrentLocale;
        return GridResult.FromPage(new GridPagedResult<ClmClauseTemplateDto>([.. page.Items.Select(t => ClmPresenter.PresentTemplate(t, locale))], page.Total, page.CurrentPage, page.PerPage));
    }
}
