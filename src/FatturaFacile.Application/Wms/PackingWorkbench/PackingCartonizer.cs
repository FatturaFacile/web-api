// <copyright file="PackingCartonizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The automatic cartonization of a packing session (Laravel "CartonizationService" and "PackingWorkbenchService::cartonize"): the
/// units still to pack are spread over the carton types of the company from the dimensions and weights of the items, as a
/// preview or as parcels opened with that content.
/// </summary>
/// <param name="catalog">The packaging catalogue.</param>
/// <param name="profiles">The logistic profiles of the items.</param>
/// <param name="stockItems">The stock items.</param>
/// <param name="lines">The packing lines.</param>
/// <param name="parcelService">The parcels.</param>
/// <param name="parcels">The parcel records.</param>
/// <param name="parcelItems">The content of the parcels.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one workbench service.")]
public sealed class PackingCartonizer(
    PackagingCatalog catalog,
    IRepository<ItemLogisticsProfile> profiles,
    IRepository<StockItem> stockItems,
    PackingLineReader lines,
    PackingParcelService parcelService,
    IRepository<ShipmentParcel> parcels,
    IRepository<ShipmentParcelItem> parcelItems,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Proposes the parcels of what is left to pack and, when asked, opens them with that content. With <paramref name="replaceOpen"/>
    /// the open parcels are first taken apart, so their content is packed again; closed parcels are never touched.
    /// </summary>
    /// <param name="session">The open session.</param>
    /// <param name="apply">Whether to create the parcels.</param>
    /// <param name="replaceOpen">Whether the content of the open parcels is packed again.</param>
    /// <param name="cartonCodes">Restricts the carton types of the proposal; null for all.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The proposal, and the parcels created when applied; saved when applied.</returns>
    public Task<(CartonPlanDto Plan, IReadOnlyList<ShipmentParcel> Created)> RunAsync(PackingSession session, bool apply, bool replaceOpen, IReadOnlyList<string>? cartonCodes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        return RunCoreAsync(session, apply, replaceOpen, cartonCodes, cancellationToken);
    }

    private static decimal Cube(decimal volumeM3) => Math.Round((decimal)Math.Cbrt((double)(volumeM3 * 1_000_000m)), 2, MidpointRounding.AwayFromZero);

    private static bool Usable(PackagingType type, IReadOnlyList<string>? cartonCodes)
    {
        var hasDimensions = type.LengthCm > 0m && type.WidthCm > 0m && type.HeightCm > 0m;
        var allowed = cartonCodes?.Contains(type.Code, StringComparer.Ordinal) ?? true;
        return hasDimensions && allowed;
    }

    private async Task<(CartonPlanDto Plan, IReadOnlyList<ShipmentParcel> Created)> RunCoreAsync(PackingSession session, bool apply, bool replaceOpen, IReadOnlyList<string>? cartonCodes, CancellationToken cancellationToken)
    {
        var orderId = session.SalesOrderId ?? throw WmsErrors.PackingSessionWithoutOrder();
        var freed = replaceOpen ? await OpenParcelQuantitiesAsync(session.Id, cancellationToken).ConfigureAwait(false) : [];
        var sessionLines = (await lines.ReadAsync(session.PickingWaveId, orderId, session.Id, cancellationToken).ConfigureAwait(false))
            .Select(l => l with { Remaining = Math.Min(l.Remaining + freed.GetValueOrDefault(l.SalesOrderLineId), l.Picked) })
            .ToList();
        var plan = await ProposeAsync(sessionLines, cartonCodes, cancellationToken).ConfigureAwait(false);
        if (!apply)
        {
            return (plan, []);
        }

        if (replaceOpen)
        {
            await TakeOpenParcelsApartAsync(session.Id, cancellationToken).ConfigureAwait(false);
        }

        var created = new List<ShipmentParcel>();
        foreach (var proposed in plan.Parcels)
        {
            var parcel = await parcelService.AddAsync(session, proposed.CartonCode, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            var content = proposed.Items
                .Select(i => new ParcelItemInput(new Optional<Guid?>(i.SalesOrderLineId), new Optional<decimal?>(i.Quantity), default))
                .ToList();
            await parcelService.UpdateAsync(parcel, session, new ParcelChange { Items = new Optional<IReadOnlyList<ParcelItemInput>?>(content) }, cancellationToken).ConfigureAwait(false);
            created.Add(parcel);
        }

        return (plan, created);
    }

    private async Task<Dictionary<Guid, decimal>> OpenParcelQuantitiesAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        var open = (await parcels.ListAsync(p => p.PackingSessionId == sessionId && p.Status == WmsPackingSessionStatuses.Open, cancellationToken).ConfigureAwait(false)).Select(p => p.Id).ToList();
        var packed = new Dictionary<Guid, decimal>();
        foreach (var item in await parcelItems.ListAsync(i => open.Contains(i.ShipmentParcelId), cancellationToken).ConfigureAwait(false))
        {
            if (item.SalesOrderItemId is { } line)
            {
                packed[line] = packed.GetValueOrDefault(line) + item.Quantity;
            }
        }

        return packed;
    }

    private async Task TakeOpenParcelsApartAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        foreach (var open in await parcels.ListAsync(p => p.PackingSessionId == sessionId && p.Status == WmsPackingSessionStatuses.Open, cancellationToken).ConfigureAwait(false))
        {
            await parcelService.RemoveWithContentAsync(open, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<CartonPlanDto> ProposeAsync(IReadOnlyList<PackingLineDto> sessionLines, IReadOnlyList<string>? cartonCodes, CancellationToken cancellationToken)
    {
        var open = sessionLines.Where(l => l.Remaining > 0m).ToList();
        if (open.Count == 0)
        {
            throw WmsErrors.CartonizationNothingToPack();
        }

        if (open.Sum(l => (int)Math.Ceiling(l.Remaining)) > PackingWorkbenchRules.MaxCartonizedUnits)
        {
            throw WmsErrors.CartonizationTooLarge(PackingWorkbenchRules.MaxCartonizedUnits);
        }

        var cartons = (await catalog.AllAsync(cartonizableOnly: true, cancellationToken).ConfigureAwait(false))
            .Where(t => Usable(t, cartonCodes))
            .ToList();
        if (cartons.Count == 0)
        {
            throw WmsErrors.CartonizationNoCartons();
        }

        var dimensions = await DimensionsAsync([.. open.Select(l => l.StockItemId).Distinct()], cancellationToken).ConfigureAwait(false);
        var items = open.ConvertAll(line =>
        {
            var found = dimensions.TryGetValue(line.StockItemId, out var size);
            return new CartonPackerItem(line.SalesOrderLineId, line.Sku, line.Remaining, line.UnitWeightKg, found ? size.Length : null, found ? size.Width : null, found ? size.Height : null);
        });
        return CartonPacker.Pack(items, cartons, PackingWorkbenchRules.FillFactorPercent);
    }

    private async Task<Dictionary<Guid, (decimal Length, decimal Width, decimal Height)>> DimensionsAsync(List<Guid> stockItemIds, CancellationToken cancellationToken)
    {
        var dimensions = new Dictionary<Guid, (decimal Length, decimal Width, decimal Height)>();
        foreach (var profile in await profiles.ListAsync(p => stockItemIds.Contains(p.StockItemId), cancellationToken).ConfigureAwait(false))
        {
            if (profile.LengthCm is { } length && profile.WidthCm is { } width && profile.HeightCm is { } height)
            {
                dimensions[profile.StockItemId] = (length, width, height);
            }
        }

        var rest = stockItemIds.Where(id => !dimensions.ContainsKey(id)).ToList();
        foreach (var item in await stockItems.ListAsync(i => rest.Contains(i.Id) && i.VolumeM3 != null && i.VolumeM3 > 0m, cancellationToken).ConfigureAwait(false))
        {
            var edge = Cube(item.VolumeM3!.Value);
            dimensions[item.Id] = (edge, edge, edge);
        }

        return dimensions;
    }
}
