// <copyright file="ListQmcPlansQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>Handles <see cref="ListQmcPlansQuery"/>.</summary>
/// <param name="plans">The plans.</param>
/// <param name="extensions">The extensions.</param>
/// <param name="book">The plan book.</param>
/// <param name="calendar">The calendar.</param>
/// <param name="gridQuery">The grid.</param>
public sealed class ListQmcPlansQueryHandler(IRepository<MaintenancePlan> plans, IRepository<QmcPlanExtension> extensions, QmcPlanBook book, ITenantCalendar calendar, IGridQuery gridQuery)
    : IRequestHandler<ListQmcPlansQuery, GridResult<QmcMaintenancePlanDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<QmcMaintenancePlanDto>> Handle(ListQmcPlansQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<MaintenancePlan> Search(IQueryable<MaintenancePlan> query, string term) =>
        query.Where(x => x.Name.ToLower().Contains(term) || x.PlanCode.ToLower().Contains(term));

    private async Task<GridResult<QmcMaintenancePlanDto>> HandleCoreAsync(ListQmcPlansQuery request, CancellationToken cancellationToken)
    {
        var filters = request.Filters;
        var query = plans.Query().Where(x => x.AssetId != null);
        if (filters.AssetId is { } asset)
        {
            query = query.Where(x => x.AssetId == asset);
        }

        if (filters.IsActive is { } active)
        {
            query = query.Where(x => x.IsActive == active);
        }

        if (filters.Strategy is { } strategy)
        {
            var matching = extensions.Query().Where(x => x.Strategy == strategy).Select(x => x.PlanId);
            var any = extensions.Query().Select(x => x.PlanId);
            query = string.Equals(strategy, QmcPlantVocabulary.Preventive, StringComparison.Ordinal)
                ? query.Where(x => matching.Contains(x.Id) || !any.Contains(x.Id))
                : query.Where(x => matching.Contains(x.Id));
        }

        if (filters.Due)
        {
            var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
            query = query.Where(x => x.NextDueDate <= today);
        }

        if (filters.Search is { } search)
        {
            query = Search(query, search.Trim().ToLowerInvariant());
        }

        var ordered = query.OrderBy(x => x.NextDueDate).ThenBy(x => x.PlanCode);
        var result = await gridQuery.ExecuteAsync(ordered, MaintenancePlanColumns.Map, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<MaintenancePlan> rows = result.IsValues ? [] : [.. result.Page!.Items];
        var described = (await book.DescribeAsync(rows, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return result.Map(x => described[x.Id]);
    }
}
