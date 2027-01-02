// <copyright file="ListSurveyDispatchesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Lists the invitations.
/// </summary>
/// <param name="dispatches">The invitations.</param>
/// <param name="templates">The rules.</param>
/// <param name="executor">The query executor.</param>
/// <param name="views">The views.</param>
public sealed class ListSurveyDispatchesQueryHandler(
    IRepository<SurveyDispatch> dispatches,
    IRepository<SurveyTemplate> templates,
    IQueryExecutor executor,
    SurveyViews views)
    : IRequestHandler<ListSurveyDispatchesQuery, GridPagedResult<SurveyDispatchDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<SurveyDispatchDto>> Handle(ListSurveyDispatchesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<SurveyDispatch> Filtered(IQueryable<SurveyDispatch> query, ListSurveyDispatchesQuery request)
    {
        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(d => d.Status == request.Status);
        }

        if (!string.IsNullOrEmpty(request.TriggerEvent))
        {
            query = query.Where(d => d.TriggerEvent == request.TriggerEvent);
        }

        if (request.CustomerId is { } customer)
        {
            query = query.Where(d => d.CustomerId == customer);
        }

        if (request.From is { } from)
        {
            var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(d => d.CreatedAt >= start);
        }

        if (request.To is { } to)
        {
            var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(d => d.CreatedAt < end);
        }

        return query;
    }

    private async Task<GridPagedResult<SurveyDispatchDto>> HandleCoreAsync(ListSurveyDispatchesQuery request, CancellationToken cancellationToken)
    {
        var query = Filtered(dispatches.Query(), request);
        if (!string.IsNullOrEmpty(request.SurveyType))
        {
            var ids = (await templates.ListAsync(t => t.SurveyType == request.SurveyType, cancellationToken).ConfigureAwait(false))
                .Select(t => t.Id)
                .ToList();
            query = query.Where(d => ids.Contains(d.SurveyTemplateId));
        }

        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(
            query.OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id).Skip((request.Page - 1) * request.PerPage).Take(request.PerPage),
            cancellationToken).ConfigureAwait(false);
        var items = await views.DispatchesAsync(rows, cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<SurveyDispatchDto>(items, total, request.Page, request.PerPage);
    }
}
