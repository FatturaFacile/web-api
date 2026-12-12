// <copyright file="BuildPalletsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.LoadUnits;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// Creates one load unit and one pallet record per planned pallet.
/// </summary>
/// <param name="planning">The planning service.</param>
/// <param name="units">The load units.</param>
/// <param name="builds">The pallet builds.</param>
/// <param name="buildParcels">The parcels on pallets.</param>
/// <param name="directory">The bin directory.</param>
/// <param name="identifiers">The unit identifiers.</param>
/// <param name="reader">The reader.</param>
/// <param name="translator">The translator.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BuildPalletsCommandHandler(
    PalletPlanningService planning,
    IRepository<LoadUnit> units,
    IRepository<PalletBuild> builds,
    IRepository<PalletBuildParcel> buildParcels,
    WmsBinDirectory directory,
    LoadUnitIdentifiers identifiers,
    PalletBuildReader reader,
    ITranslator translator,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork)
    : IRequestHandler<BuildPalletsCommand, IReadOnlyList<PalletBuildDto>>
{
    private const string DefaultNote = "Consolidated pallet: :parcels parcels of :orders orders to :destination.";

    /// <inheritdoc />
    public Task<IReadOnlyList<PalletBuildDto>> Handle(BuildPalletsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PalletBuildDto>> HandleCoreAsync(BuildPalletsCommand command, CancellationToken cancellationToken)
    {
        var warehouseId = command.Criteria.WarehouseId.Value!.Value;
        if (command.BinId.Value is { } binId)
        {
            var bin = await directory.FindAsync(binId, cancellationToken).ConfigureAwait(false);
            if (bin is null || bin.WarehouseId != warehouseId)
            {
                throw WmsErrors.LoadUnitBinOtherWarehouse(bin?.Code ?? binId.ToString());
            }
        }

        var plan = await planning.PlanAsync(command.Criteria, cancellationToken).ConfigureAwait(false);
        if (plan.Summary.Pallets == 0)
        {
            throw PalletErrors.NothingToBuild();
        }

        var note = await translator.TranslateAsync("wms.pallet.unit_note", cancellationToken: cancellationToken).ConfigureAwait(false) ?? DefaultNote;
        var built = new List<PalletBuild>();
        foreach (var group in plan.Groups)
        {
            var destination = new PalletDestination(group.DestinationKey, group.DestinationCountry, group.DestinationPostalCode, group.Carrier);
            foreach (var pallet in group.Pallets)
            {
                var unit = await CreateUnitAsync(warehouseId, command.BinId.Value, plan.Spec, pallet, cancellationToken).ConfigureAwait(false);
                unit.Describe(
                    isHazmat: false,
                    note.Replace(":parcels", pallet.ParcelsCount.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
                        .Replace(":orders", pallet.OrdersCount.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
                        .Replace(":destination", group.DestinationKey, StringComparison.Ordinal));
                await units.AddAsync(unit, cancellationToken).ConfigureAwait(false);

                var load = new PalletLoad(pallet.ParcelsCount, pallet.OrdersCount, pallet.ParcelsWeightKg, pallet.GrossWeightKg, pallet.VolumeM3, pallet.StackHeightCm);
                var build = new PalletBuild(warehouseId, unit.Id, destination, load);
                build.AssignTenant(tenants.TenantId);
                await builds.AddAsync(build, cancellationToken).ConfigureAwait(false);
                foreach (var placement in pallet.Parcels)
                {
                    var row = new PalletBuildParcel(build.Id, placement);
                    row.AssignTenant(tenants.TenantId);
                    await buildParcels.AddAsync(row, cancellationToken).ConfigureAwait(false);
                }

                // The identifiers of the next unit are read from the database.
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                built.Add(build);
            }
        }

        return await reader.PresentAsync(built, cancellationToken).ConfigureAwait(false);
    }

    private async Task<LoadUnit> CreateUnitAsync(Guid warehouseId, Guid? binId, PalletSpec spec, PlannedPalletDto pallet, CancellationToken cancellationToken)
    {
        var dimensions = new LoadUnitDimensions(spec.TareKg, spec.MaxWeightKg, spec.LengthCm, spec.WidthCm, pallet.StackHeightCm);
        var identity = new LoadUnitIdentity(
            await identifiers.NextLpnAsync(cancellationToken).ConfigureAwait(false),
            await identifiers.NextSsccAsync(cancellationToken).ConfigureAwait(false));
        var unit = new LoadUnit(warehouseId, binId, identity, spec.ContainerType, dimensions);
        unit.Open();
        unit.AssignTenant(tenants.TenantId);
        return unit;
    }
}
