// <copyright file="ListInspectionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>Handles <see cref="ListInspectionsQuery"/>.</summary>
/// <param name="book">The inspection book.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="plans">The plans.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListInspectionsQueryHandler(InspectionBook book, IRepository<QmcInspection> inspections, IRepository<QmcInspectionPlan> plans, IGridQuery gridQuery) : IRequestHandler<ListInspectionsQuery, GridResult<InspectionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<InspectionDto>> Handle(ListInspectionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<QmcInspection> Select(IQueryable<QmcInspection> query, InspectionFilters filters)
    {
        if (filters.Status is { } status)
        {
            query = query.Where(x => x.Status == status);
        }

        if (filters.Type is { } type)
        {
            query = query.Where(x => x.Type == type);
        }

        if (filters.PlanId is { } plan)
        {
            query = query.Where(x => x.PlanId == plan);
        }

        if (filters.ReferenceType is { } referenceType)
        {
            query = query.Where(x => x.ReferenceType == referenceType);
        }

        if (filters.LotNumber is { } lot)
        {
            query = query.Where(x => x.LotNumber == lot);
        }

        if (filters.InspectorId is { } inspector)
        {
            query = query.Where(x => x.InspectorId == inspector);
        }

        if (filters.From is { } from)
        {
            var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(x => x.CreatedAt >= start);
        }

        if (filters.To is { } to && to < DateOnly.MaxValue)
        {
            var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(x => x.CreatedAt < end);
        }

        return filters.Search is { } search ? Search(query, search.Trim().ToLowerInvariant()) : query;
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<QmcInspection> Search(IQueryable<QmcInspection> query, string term) =>
        query.Where(x => x.Number.ToLower().Contains(term)
            || (x.LotNumber ?? string.Empty).ToLower().Contains(term)
            || (x.SerialNumber ?? string.Empty).ToLower().Contains(term));

    private async Task<GridResult<InspectionDto>> HandleCoreAsync(ListInspectionsQuery request, CancellationToken cancellationToken)
    {
        var ordered = Select(inspections.Query(), request.Filters).OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Number);
        var result = await gridQuery.ExecuteAsync(ordered, InspectionListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        List<Guid> ids = result.IsValues ? [] : [.. result.Page!.Items.Select(x => x.PlanId).Distinct()];
        var found = (await plans.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return result.Map(x => book.Summarize(x, found.GetValueOrDefault(x.PlanId)));
    }
}
