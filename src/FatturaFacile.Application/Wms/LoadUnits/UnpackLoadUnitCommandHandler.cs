// <copyright file="UnpackLoadUnitCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Handles <see cref="UnpackLoadUnitCommand"/>.
/// </summary>
/// <param name="scope">The unit steps.</param>
/// <param name="lines">The content lines.</param>
public sealed class UnpackLoadUnitCommandHandler(LoadUnitScope scope, IRepository<LoadUnitItem> lines) : IRequestHandler<UnpackLoadUnitCommand, LoadUnitDto>
{
    /// <inheritdoc/>
    public Task<LoadUnitDto> Handle(UnpackLoadUnitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LoadUnitDto> HandleCoreAsync(UnpackLoadUnitCommand command, CancellationToken cancellationToken)
    {
        var unit = await scope.LoadEditableAsync(command.LoadUnitId, cancellationToken).ConfigureAwait(false);
        var unitId = unit.Id;
        var itemId = command.StockItemId.Value!.Value;
        var lotId = command.LotId.Value;
        var quantity = InventoryMath.Quantity(command.Quantity.Value!.Value);
        var found = await lines.ListAsync(l => l.LoadUnitId == unitId && l.StockItemId == itemId && l.LotId == lotId, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0 || quantity <= 0m || found[0].Quantity < quantity)
        {
            throw LoadUnitActionErrors.UnpackExceeds();
        }

        var line = found[0];
        if (line.Quantity == quantity)
        {
            lines.Remove(line);
        }
        else
        {
            line.ChangeQuantity(line.Quantity - quantity);
            lines.Update(line);
        }

        await scope.SaveAsync(unit, cancellationToken).ConfigureAwait(false);
        return await scope.PresentAsync(unit, cancellationToken).ConfigureAwait(false);
    }
}
