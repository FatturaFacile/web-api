// <copyright file="UnnestLoadUnitCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Handles <see cref="UnnestLoadUnitCommand"/>.
/// </summary>
/// <param name="scope">The unit steps.</param>
public sealed class UnnestLoadUnitCommandHandler(LoadUnitScope scope) : IRequestHandler<UnnestLoadUnitCommand, LoadUnitDto>
{
    /// <inheritdoc/>
    public Task<LoadUnitDto> Handle(UnnestLoadUnitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LoadUnitDto> HandleCoreAsync(UnnestLoadUnitCommand command, CancellationToken cancellationToken)
    {
        var unit = await scope.LoadEditableAsync(command.LoadUnitId, cancellationToken).ConfigureAwait(false);
        unit.NestIn(parentId: null);
        await scope.SaveAsync(unit, cancellationToken).ConfigureAwait(false);
        return await scope.PresentAsync(unit, cancellationToken).ConfigureAwait(false);
    }
}
