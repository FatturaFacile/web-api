// <copyright file="ListInspectionPlansQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>Handles <see cref="ListInspectionPlansQuery"/>.</summary>
/// <param name="book">The plan book.</param>
/// <param name="plans">The plans.</param>
/// <param name="items">The characteristics.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListInspectionPlansQueryHandler(InspectionPlanBook book, IRepository<QmcInspectionPlan> plans, IRepository<QmcInspectionPlanItem> items, IGridQuery gridQuery) : IRequestHandler<ListInspectionPlansQuery, GridResult<InspectionPlanDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<InspectionPlanDto>> Handle(ListInspectionPlansQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<QmcInspectionPlan> Select(IQueryable<QmcInspectionPlan> query, ListInspectionPlansQuery request)
    {
        if (request.Status is { } status)
        {
            query = query.Where(x => x.Status == status);
        }

        if (request.Scope is { } scope)
        {
            query = query.Where(x => x.Scope == scope);
        }

        if (request.ItemId is { } item)
        {
            query = query.Where(x => x.ItemId == item);
        }

        if (request.SamplingMethod is { } method)
        {
            query = query.Where(x => x.SamplingMethod == method);
        }

        if (request.IsActive is { } active)
        {
            query = query.Where(x => x.IsActive == active);
        }

        if (request.Search is { } search)
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(x => x.Code.ToLower().Contains(term) || x.Name.ToLower().Contains(term));
        }

        return query;
    }

    private async Task<GridResult<InspectionPlanDto>> HandleCoreAsync(ListInspectionPlansQuery request, CancellationToken cancellationToken)
    {
        var ordered = Select(plans.Query(), request).OrderBy(x => x.Code).ThenByDescending(x => x.Revision);
        var result = await gridQuery.ExecuteAsync(ordered, InspectionPlanListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        List<Guid> ids = result.IsValues ? [] : [.. result.Page!.Items.Select(x => x.Id)];
        var found = await items.ListAsync(x => ids.Contains(x.PlanId), cancellationToken).ConfigureAwait(false);
        var counts = found.GroupBy(x => x.PlanId).ToDictionary(g => g.Key, g => g.Count());
        return result.Map(x => book.Summarize(x, counts.GetValueOrDefault(x.Id)));
    }
}
