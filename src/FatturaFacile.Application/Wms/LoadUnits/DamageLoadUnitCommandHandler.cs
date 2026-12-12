// <copyright file="DamageLoadUnitCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Marks a unit damaged, unless it already left the warehouse.
/// </summary>
/// <param name="scope">The unit scope.</param>
public sealed class DamageLoadUnitCommandHandler(LoadUnitScope scope) : IRequestHandler<DamageLoadUnitCommand, LoadUnitDto>
{
    /// <inheritdoc />
    public Task<LoadUnitDto> Handle(DamageLoadUnitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LoadUnitDto> HandleCoreAsync(DamageLoadUnitCommand command, CancellationToken cancellationToken)
    {
        var unit = await scope.LoadAsync(command.LoadUnitId, cancellationToken).ConfigureAwait(false);
        if (WmsLoadUnitStatuses.Terminal.Contains(unit.Status, StringComparer.Ordinal))
        {
            throw LoadUnitActionErrors.StatusNotAllowed(unit.Status);
        }

        unit.MarkDamaged(command.Notes.Value);
        await scope.SaveAsync(unit, cancellationToken).ConfigureAwait(false);
        return await scope.PresentAsync(unit, cancellationToken).ConfigureAwait(false);
    }
}
