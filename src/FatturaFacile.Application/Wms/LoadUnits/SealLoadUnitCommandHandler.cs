// <copyright file="SealLoadUnitCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Seals an open or stored unit that holds something.
/// </summary>
/// <param name="scope">The unit scope.</param>
/// <param name="metrics">The unit metrics.</param>
/// <param name="clock">The clock.</param>
public sealed class SealLoadUnitCommandHandler(LoadUnitScope scope, LoadUnitMetricsBuilder metrics, IDateTimeProvider clock)
    : IRequestHandler<SealLoadUnitCommand, LoadUnitDto>
{
    /// <inheritdoc />
    public Task<LoadUnitDto> Handle(SealLoadUnitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LoadUnitDto> HandleCoreAsync(SealLoadUnitCommand command, CancellationToken cancellationToken)
    {
        var unit = await scope.LoadAsync(command.LoadUnitId, cancellationToken).ConfigureAwait(false);
        var sealable = string.Equals(unit.Status, WmsLoadUnitStatuses.Open, StringComparison.Ordinal)
            || string.Equals(unit.Status, WmsLoadUnitStatuses.Stored, StringComparison.Ordinal);
        if (!sealable || (await metrics.BuildAsync([unit], cancellationToken).ConfigureAwait(false))[unit.Id].ItemLines == 0)
        {
            throw LoadUnitActionErrors.SealNeedsContent();
        }

        unit.Seal(command.SealNumber.Value, clock.UtcNow);
        await scope.SaveAsync(unit, cancellationToken).ConfigureAwait(false);
        return await scope.PresentAsync(unit, cancellationToken).ConfigureAwait(false);
    }
}
