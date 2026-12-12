// <copyright file="DissolvePalletBuildCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// Removes the empty load unit of a pallet and frees its parcels.
/// </summary>
/// <param name="builds">The pallet builds.</param>
/// <param name="buildParcels">The parcels on pallets.</param>
/// <param name="units">The load units.</param>
/// <param name="lines">The unit content.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DissolvePalletBuildCommandHandler(
    IRepository<PalletBuild> builds,
    IRepository<PalletBuildParcel> buildParcels,
    IRepository<LoadUnit> units,
    IRepository<LoadUnitItem> lines,
    PalletBuildReader reader,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DissolvePalletBuildCommand, PalletBuildDto>
{
    /// <inheritdoc />
    public Task<PalletBuildDto> Handle(DissolvePalletBuildCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PalletBuildDto> HandleCoreAsync(DissolvePalletBuildCommand command, CancellationToken cancellationToken)
    {
        var build = await builds.GetByIdAsync(command.PalletBuildId, cancellationToken).ConfigureAwait(false) ?? throw PalletErrors.NotFound();
        if (!string.Equals(build.Status, WmsPalletBuildStatuses.Built, StringComparison.Ordinal))
        {
            throw PalletErrors.NotBuilt();
        }

        if (await units.GetByIdAsync(build.LoadUnitId, cancellationToken).ConfigureAwait(false) is { } unit)
        {
            if (!WmsLoadUnitStatuses.Editable.Contains(unit.Status, StringComparer.Ordinal))
            {
                throw PalletErrors.AlreadyMoving(unit.Status);
            }

            var unitId = unit.Id;
            if (await lines.AnyAsync(l => l.LoadUnitId == unitId, cancellationToken).ConfigureAwait(false)
                || await units.AnyAsync(u => u.ParentLoadUnitId == unitId, cancellationToken).ConfigureAwait(false))
            {
                throw WmsErrors.LoadUnitNotEmpty();
            }

            units.Remove(unit);
        }

        var buildId = build.Id;
        foreach (var row in await buildParcels.ListAsync(p => p.PalletBuildId == buildId, cancellationToken).ConfigureAwait(false))
        {
            buildParcels.Remove(row);
        }

        build.Dissolve();
        builds.Update(build);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentOneAsync(build, cancellationToken).ConfigureAwait(false);
    }
}
