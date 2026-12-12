// <copyright file="ReopenLoadUnitCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Breaks the seal of a unit.
/// </summary>
/// <param name="scope">The unit scope.</param>
public sealed class ReopenLoadUnitCommandHandler(LoadUnitScope scope) : IRequestHandler<ReopenLoadUnitCommand, LoadUnitDto>
{
    /// <inheritdoc />
    public Task<LoadUnitDto> Handle(ReopenLoadUnitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LoadUnitDto> HandleCoreAsync(ReopenLoadUnitCommand command, CancellationToken cancellationToken)
    {
        var unit = await scope.LoadAsync(command.LoadUnitId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(unit.Status, WmsLoadUnitStatuses.Sealed, StringComparison.Ordinal))
        {
            throw LoadUnitActionErrors.StatusNotAllowed(unit.Status);
        }

        unit.Reopen();
        await scope.SaveAsync(unit, cancellationToken).ConfigureAwait(false);
        return await scope.PresentAsync(unit, cancellationToken).ConfigureAwait(false);
    }
}
