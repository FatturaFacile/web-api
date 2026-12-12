// <copyright file="PalletBuildReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// Builds the DTOs of pallet builds.
/// </summary>
/// <param name="buildParcels">The parcels on pallets.</param>
/// <param name="units">The load units.</param>
/// <param name="parcels">The parcels.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PalletBuildReader(
    IRepository<PalletBuildParcel> buildParcels,
    IRepository<LoadUnit> units,
    IRepository<ShipmentParcel> parcels,
    IRepository<SalesOrder> orders,
    IMapper mapper)
{
    /// <summary>Presents pallets.</summary>
    /// <param name="builds">The pallets.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs in the same order.</returns>
    public Task<IReadOnlyList<PalletBuildDto>> PresentAsync(IReadOnlyList<PalletBuild> builds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(builds);
        return PresentCoreAsync(builds, cancellationToken);
    }

    /// <summary>Presents one pallet.</summary>
    /// <param name="build">The pallet.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public async Task<PalletBuildDto> PresentOneAsync(PalletBuild build, CancellationToken cancellationToken) =>
        (await PresentAsync([build], cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<PalletBuildDto>> PresentCoreAsync(IReadOnlyList<PalletBuild> builds, CancellationToken cancellationToken)
    {
        if (builds.Count == 0)
        {
            return [];
        }

        var buildIds = builds.Select(b => b.Id).ToList();
        var unitIds = builds.Select(b => b.LoadUnitId).ToList();
        var rows = await buildParcels.ListAsync(p => buildIds.Contains(p.PalletBuildId), cancellationToken).ConfigureAwait(false);
        var parcelIds = rows.Select(r => r.ShipmentParcelId).Distinct().ToList();
        var orderIds = rows.Select(r => r.SalesOrderId).Distinct().ToList();
        var unitById = (await units.ListAsync(u => unitIds.Contains(u.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(u => u.Id);
        var parcelById = (await parcels.ListAsync(p => parcelIds.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var orderById = (await orders.ListAsync(o => orderIds.Contains(o.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id);
        var parcelsOf = rows.OrderBy(r => r.LayerNumber).ThenBy(r => r.Position).ToLookup(r => r.PalletBuildId);

        return builds.Select(build =>
        {
            var unit = unitById.GetValueOrDefault(build.LoadUnitId);
            return mapper.Map<PalletBuildDto>(build) with
            {
                Lpn = unit?.Lpn,
                Sscc = unit?.Sscc,
                ContainerType = unit?.ContainerType,
                UnitStatus = unit?.Status,
                Parcels = parcelsOf[build.Id].Select(r => mapper.Map<PalletBuildParcelDto>(r) with
                {
                    ParcelNumber = parcelById.GetValueOrDefault(r.ShipmentParcelId)?.ParcelNumber,
                    SsccCode = parcelById.GetValueOrDefault(r.ShipmentParcelId)?.SsccCode,
                    OrderNumber = orderById.GetValueOrDefault(r.SalesOrderId)?.OrderNumber,
                }).ToList(),
            };
        }).ToList();
    }
}
