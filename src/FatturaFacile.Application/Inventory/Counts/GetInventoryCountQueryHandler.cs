// <copyright file="GetInventoryCountQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Handles <see cref="GetInventoryCountQuery"/> (the legacy "InventoryCountController::show").
/// </summary>
/// <param name="loader">The session loader.</param>
/// <param name="policies">The counting policy.</param>
public sealed class GetInventoryCountQueryHandler(InventoryCountLoader loader, CountPolicyReader policies)
    : IRequestHandler<GetInventoryCountQuery, InventoryCountSessionDto>
{
    /// <inheritdoc/>
    public Task<InventoryCountSessionDto> Handle(GetInventoryCountQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryCountSessionDto> HandleCoreAsync(GetInventoryCountQuery request, CancellationToken cancellationToken)
    {
        var session = await loader.SessionAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var warehouse = await loader.WarehouseAsync(session, cancellationToken).ConfigureAwait(false);
        var lines = await loader.LinesAsync(session.Id, cancellationToken).ConfigureAwait(false);
        var policy = await policies.CurrentAsync(cancellationToken).ConfigureAwait(false);
        return InventoryCountSessionDto.From(session, warehouse, lines, !session.IsBlind || policy.RevealFirstCountOnRecount);
    }
}
