// <copyright file="ListCmmsPlansQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Handles <see cref="ListCmmsPlansQuery"/>.</summary>
/// <param name="plans">The plans.</param>
/// <param name="book">The plan reader.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListCmmsPlansQueryHandler(IRepository<MaintenancePlan> plans, CmmsPlanBook book, IGridQuery gridQuery)
    : IRequestHandler<ListCmmsPlansQuery, GridResult<CmmsPlanDto>>
{
    private static readonly GridColumnMap<MaintenancePlan> Columns = new GridColumnMap<MaintenancePlan>()
        .Add("id", x => x.Id)
        .Add("code", x => x.PlanCode)
        .Add("name", x => x.Name)
        .Add("next_due_date", x => x.NextDueDate)
        .Add("is_active", x => x.IsActive);

    /// <inheritdoc/>
    public Task<GridResult<CmmsPlanDto>> Handle(ListCmmsPlansQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<MaintenancePlan> Search(IQueryable<MaintenancePlan> query, string term) =>
        query.Where(x => x.PlanCode.ToLower().Contains(term) || x.Name.ToLower().Contains(term));

    private IQueryable<MaintenancePlan> Select(CmmsPlanFilters filters)
    {
        var query = plans.Query().Where(x => x.AssetId != null);
        if (filters.AssetId is { } asset)
        {
            query = query.Where(x => x.AssetId == asset);
        }

        if (filters.TriggerType is { } trigger)
        {
            var stored = CmmsPlanVocabulary.ToPlanTrigger(trigger);
            query = query.Where(x => x.TriggerType == stored);
        }

        if (filters.IsActive is { } active)
        {
            query = query.Where(x => x.IsActive == active);
        }

        if (filters.Search is { } search)
        {
            query = Search(query, search.Trim().ToLowerInvariant());
        }

        return query.OrderBy(x => x.PlanCode);
    }

    private async Task<GridResult<CmmsPlanDto>> HandleCoreAsync(ListCmmsPlansQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(Select(request.Filters), Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<MaintenancePlan> rows = result.IsValues ? [] : [.. result.Page!.Items];
        var described = (await book.ListAsync(rows, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return result.Map(x => described[x.Id]);
    }
}
