// <copyright file="ListAllConditionReadingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.QualityMaintenance.Assets;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>Handles <see cref="ListAllConditionReadingsQuery"/>.</summary>
/// <param name="readings">The readings.</param>
/// <param name="book">The reading book.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListAllConditionReadingsQueryHandler(IRepository<QmcConditionReading> readings, ConditionReadingBook book, IGridQuery gridQuery)
    : IRequestHandler<ListAllConditionReadingsQuery, GridResult<ConditionReadingDto>>
{
    private static readonly GridColumnMap<QmcConditionReading> Columns = new GridColumnMap<QmcConditionReading>()
        .Add("id", x => x.Id)
        .Add("value", x => x.Value)
        .Add("read_at", x => x.ReadAt)
        .Add("status", x => x.Status)
        .Add("source", x => x.Source);

    /// <inheritdoc/>
    public Task<GridResult<ConditionReadingDto>> Handle(ListAllConditionReadingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<QmcConditionReading> Select(IQueryable<QmcConditionReading> query, ConditionReadingFilters filters)
    {
        if (filters.AssetId is { } asset)
        {
            query = query.Where(x => x.AssetId == asset);
        }

        if (filters.RuleId is { } rule)
        {
            query = query.Where(x => x.RuleId == rule);
        }

        if (filters.Status is { } status)
        {
            query = query.Where(x => x.Status == status);
        }

        if (filters.Source is { } source)
        {
            query = query.Where(x => x.Source == source);
        }

        if (filters.From is { } from)
        {
            var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(x => x.ReadAt >= start);
        }

        if (filters.To is { } to)
        {
            var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(x => x.ReadAt < end);
        }

        return query;
    }

    private async Task<GridResult<ConditionReadingDto>> HandleCoreAsync(ListAllConditionReadingsQuery request, CancellationToken cancellationToken)
    {
        var query = Select(readings.Query(), request.Filters).OrderByDescending(x => x.ReadAt).ThenByDescending(x => x.CreatedAt);
        var result = await gridQuery.ExecuteAsync(query, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<QmcConditionReading> rows = result.IsValues ? [] : [.. result.Page!.Items];
        var described = (await book.DescribeAsync(rows, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return result.Map(x => described[x.Id]);
    }
}
