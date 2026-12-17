// <copyright file="ListConditionReadingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>Handles <see cref="ListConditionReadingsQuery"/>.</summary>
/// <param name="assets">The asset book.</param>
/// <param name="readings">The readings.</param>
/// <param name="book">The reading book.</param>
/// <param name="gridQuery">The grid.</param>
public sealed class ListConditionReadingsQueryHandler(PlantAssetBook assets, IRepository<QmcConditionReading> readings, ConditionReadingBook book, IGridQuery gridQuery)
    : IRequestHandler<ListConditionReadingsQuery, GridResult<ConditionReadingDto>>
{
    private static readonly GridColumnMap<QmcConditionReading> Columns = new GridColumnMap<QmcConditionReading>()
        .Add("id", x => x.Id)
        .Add("value", x => x.Value)
        .Add("read_at", x => x.ReadAt)
        .Add("status", x => x.Status)
        .Add("source", x => x.Source);

    /// <inheritdoc/>
    public Task<GridResult<ConditionReadingDto>> Handle(ListConditionReadingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ConditionReadingDto>> HandleCoreAsync(ListConditionReadingsQuery request, CancellationToken cancellationToken)
    {
        var asset = await assets.RequireAsync(request.AssetId, cancellationToken).ConfigureAwait(false);
        var assetId = asset.Id;
        var query = readings.Query().Where(x => x.AssetId == assetId);
        if (request.RuleId is { } rule)
        {
            query = query.Where(x => x.RuleId == rule);
        }

        if (request.Status is { } status)
        {
            query = query.Where(x => x.Status == status);
        }

        if (request.From is { } from)
        {
            var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(x => x.ReadAt >= start);
        }

        if (request.To is { } to)
        {
            var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(x => x.ReadAt < end);
        }

        var result = await gridQuery.ExecuteAsync(query.OrderByDescending(x => x.ReadAt), Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<QmcConditionReading> rows = result.IsValues ? [] : [.. result.Page!.Items];
        var described = (await book.DescribeAsync(rows, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return result.Map(x => described[x.Id]);
    }
}
