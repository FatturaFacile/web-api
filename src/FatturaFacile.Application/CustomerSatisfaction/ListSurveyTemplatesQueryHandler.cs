// <copyright file="ListSurveyTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Lists the rules by event, priority and code.
/// </summary>
/// <param name="templates">The rules.</param>
/// <param name="executor">The query executor.</param>
public sealed class ListSurveyTemplatesQueryHandler(IRepository<SurveyTemplate> templates, IQueryExecutor executor)
    : IRequestHandler<ListSurveyTemplatesQuery, GridPagedResult<SurveyTemplateDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<SurveyTemplateDto>> Handle(ListSurveyTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Performance", "CA1862:Use the 'StringComparison' method overloads", Justification = "The comparison is translated to SQL.")]
    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The comparison is translated to SQL.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture", Justification = "The comparison is translated to SQL.")]
    [SuppressMessage("Globalization", "MA0011:IFormatProvider is missing", Justification = "The comparison is translated to SQL.")]
    private async Task<GridPagedResult<SurveyTemplateDto>> HandleCoreAsync(ListSurveyTemplatesQuery request, CancellationToken cancellationToken)
    {
        var query = templates.Query();
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToLowerInvariant();
            query = query.Where(t => t.Name.ToLower().Contains(term) || t.Code.ToLower().Contains(term));
        }

        if (!string.IsNullOrEmpty(request.SurveyType))
        {
            query = query.Where(t => t.SurveyType == request.SurveyType);
        }

        if (!string.IsNullOrEmpty(request.TriggerEvent))
        {
            query = query.Where(t => t.TriggerEvent == request.TriggerEvent);
        }

        if (request.IsActive is { } active)
        {
            query = query.Where(t => t.IsActive == active);
        }

        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(
            query.OrderBy(t => t.TriggerEvent).ThenBy(t => t.Priority).ThenBy(t => t.Code).Skip((request.Page - 1) * request.PerPage).Take(request.PerPage),
            cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<SurveyTemplateDto>([.. rows.Select(SurveyViews.Template)], total, request.Page, request.PerPage);
    }
}
