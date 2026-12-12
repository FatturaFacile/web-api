// <copyright file="NestLoadUnitCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Handles <see cref="NestLoadUnitCommand"/> (Laravel "LoadUnitService::nest"): both units stand in the same bin, the target can
/// hold units and the nesting does not loop.
/// </summary>
/// <param name="scope">The unit steps.</param>
/// <param name="family">The nested units.</param>
public sealed class NestLoadUnitCommandHandler(LoadUnitScope scope, LoadUnitFamily family) : IRequestHandler<NestLoadUnitCommand, LoadUnitDto>
{
    /// <inheritdoc/>
    public Task<LoadUnitDto> Handle(NestLoadUnitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LoadUnitDto> HandleCoreAsync(NestLoadUnitCommand command, CancellationToken cancellationToken)
    {
        var child = await scope.LoadEditableAsync(command.LoadUnitId, cancellationToken).ConfigureAwait(false);
        var parent = await scope.LoadEditableAsync(command.TargetLoadUnitId.Value!.Value, cancellationToken).ConfigureAwait(false);
        if (child.Id == parent.Id || (await family.IdsAsync(child.Id, cancellationToken).ConfigureAwait(false)).Contains(parent.Id))
        {
            throw LoadUnitActionErrors.NestLoop();
        }

        if (!WmsContainerTypes.IsCarrier(parent.ContainerType))
        {
            throw LoadUnitActionErrors.ParentNotCarrier(parent.ContainerType);
        }

        if (child.WarehouseId != parent.WarehouseId || child.BinId is null || child.BinId != parent.BinId)
        {
            throw LoadUnitActionErrors.NestSameBin();
        }

        child.NestIn(parent.Id);
        parent.Open();

        // Both versions move, so two opposite nestings at the same moment cannot build a loop.
        await scope.SaveAsync(parent, cancellationToken).ConfigureAwait(false);
        await scope.SaveAsync(child, cancellationToken).ConfigureAwait(false);
        return await scope.PresentAsync(child, cancellationToken).ConfigureAwait(false);
    }
}
