// <copyright file="ListShortagesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Handles <see cref="ListShortagesQuery"/>.</summary>
/// <param name="shortages">The shortages.</param>
/// <param name="reader">The item names.</param>
/// <param name="gridQuery">The grid.</param>
public sealed class ListShortagesQueryHandler(IRepository<ManufacturingMrpShortage> shortages, PlanningItemNames reader, IGridQuery gridQuery)
    : IRequestHandler<ListShortagesQuery, GridResult<MrpShortageDto>>
{
    private static readonly GridColumnMap<ManufacturingMrpShortage> Columns = new GridColumnMap<ManufacturingMrpShortage>()
        .Add("id", x => x.Id)
        .Add("mfg_item_id", x => x.ItemId)
        .Add("required_date", x => x.RequiredDate)
        .Add("net_shortage", x => x.NetShortage)
        .Add("recommended_action", x => x.RecommendedAction);

    /// <inheritdoc/>
    public Task<GridResult<MrpShortageDto>> Handle(ListShortagesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<MrpShortageDto>> HandleCoreAsync(ListShortagesQuery request, CancellationToken cancellationToken)
    {
        var selection = shortages.Query();
        if (!string.IsNullOrWhiteSpace(request.MrpRunId))
        {
            var runId = Guid.TryParse(request.MrpRunId, out var parsed) ? parsed : Guid.Empty;
            selection = selection.Where(s => s.MrpRunId == runId);
        }

        var ordered = selection.OrderBy(s => s.RequiredDate).ThenBy(s => s.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result.Map(_ => new MrpShortageDto());
        }

        var byId = (await reader.DescribeAsync([.. page.Items], cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id);
        return result.Map(s => byId[s.Id]);
    }
}
