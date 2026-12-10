// <copyright file="GetInventoryCountSheetQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Handles <see cref="GetInventoryCountSheetQuery"/> (the legacy "CountWorkflowController::sheet"). In a blind session the sheet never
/// carries the system quantity, the unit cost or the variance, and the first count of a recounted line only when the policy reveals it.
/// </summary>
/// <param name="loader">The session loader.</param>
/// <param name="lines">The count lines.</param>
/// <param name="policies">The counting policy.</param>
public sealed class GetInventoryCountSheetQueryHandler(InventoryCountLoader loader, IRepository<InventoryCountLine> lines, CountPolicyReader policies)
    : IRequestHandler<GetInventoryCountSheetQuery, InventoryCountSheetDto>
{
    /// <inheritdoc/>
    public Task<InventoryCountSheetDto> Handle(GetInventoryCountSheetQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryCountSheetDto> HandleCoreAsync(GetInventoryCountSheetQuery request, CancellationToken cancellationToken)
    {
        var session = await loader.SessionAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var policy = await policies.CurrentAsync(cancellationToken).ConfigureAwait(false);
        var revealFirst = !session.IsBlind || policy.RevealFirstCountOnRecount;
        var found = request.PendingOnly
            ? await lines.ListAsync(l => l.InventoryCountSessionId == session.Id && l.CountedQuantity == null, cancellationToken).ConfigureAwait(false)
            : await lines.ListAsync(l => l.InventoryCountSessionId == session.Id, cancellationToken).ConfigureAwait(false);
        var rows = found.OrderBy(l => l.WarehouseBinId).ThenBy(l => l.Id).Select(l => InventoryCountLineMap.From(l, !session.IsBlind, revealFirst)).ToList();
        return new InventoryCountSheetDto(InventoryCountSessionDto.From(session, warehouse: null, lines: null, revealFirstCount: false), rows);
    }
}
