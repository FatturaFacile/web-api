// <copyright file="GetWmsCountSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Counts;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.Scanning.Workflows;
using MediatR;

namespace FatturaFacile.Application.Wms.InventoryCounts;

/// <summary>Handles <see cref="GetWmsCountSummaryQuery"/>.</summary>
/// <param name="loader">The count loader.</param>
/// <param name="guard">The count guard.</param>
public sealed class GetWmsCountSummaryQueryHandler(InventoryCountLoader loader, InventoryCountGuard guard) : IRequestHandler<GetWmsCountSummaryQuery, WmsCountSummaryDto>
{
    /// <inheritdoc />
    public Task<WmsCountSummaryDto> Handle(GetWmsCountSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WmsCountSummaryDto> HandleCoreAsync(GetWmsCountSummaryQuery query, CancellationToken cancellationToken)
    {
        var session = await loader.SessionAsync(query.Id, cancellationToken).ConfigureAwait(false);
        var reveal = WmsRules.ReadBooleanFilter(query.Reveal) == true;
        if (reveal)
        {
            await guard.EnsureVarianceViewerAsync(cancellationToken).ConfigureAwait(false);
        }

        var rows = await loader.LinesAsync(session.Id, cancellationToken).ConfigureAwait(false);
        var counted = rows.Where(l => l.CountedQuantity is not null).ToList();
        var differing = counted.Where(l => l.DiscrepancyQuantity != 0m).ToList();
        var hide = session.IsBlind && !reveal;
        return new WmsCountSummaryDto(
            session.Id,
            session.SessionNumber,
            session.Status,
            session.IsBlind,
            rows.Count,
            counted.Count,
            differing.Count,
            hide ? null : differing.Sum(l => l.DiscrepancyValuation),
            rows.Count(l => l.RecountRequired),
            [.. rows.OrderBy(l => l.Id).Select(l => (IReadOnlyDictionary<string, object?>)InventoryCountWorkflow.Present(l, hide))]);
    }
}
