// <copyright file="PackingParcelService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The parcels of a packing session: adding, changing the packaging and the content, weighing, deleting and closing them
/// (Laravel "PackingWorkbenchService": addParcel, updateParcel, recordWeight, deleteParcel, closeParcel).
/// </summary>
/// <param name="sessions">The packing sessions.</param>
/// <param name="parcels">The parcels.</param>
/// <param name="parcelItems">The content of the parcels.</param>
/// <param name="catalog">The packaging catalogue.</param>
/// <param name="lines">The packing lines.</param>
/// <param name="ssccs">The SSCC allocator.</param>
/// <param name="labels">The labels.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one workbench service.")]
public sealed class PackingParcelService(
    IRepository<PackingSession> sessions,
    IRepository<ShipmentParcel> parcels,
    IRepository<ShipmentParcelItem> parcelItems,
    PackagingCatalog catalog,
    PackingLineReader lines,
    PackingSsccAllocator ssccs,
    PackingLabelService labels,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    /// <summary>Adds the next parcel ("collo n") to a session, optionally with a packaging type; nothing is saved.</summary>
    /// <param name="session">The open session.</param>
    /// <param name="packagingTypeCode">The packaging type, null for none.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new parcel, tracked for insertion.</returns>
    public Task<ShipmentParcel> AddAsync(PackingSession session, string? packagingTypeCode, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        return AddCoreAsync(session, packagingTypeCode, cancellationToken);
    }

    /// <summary>Sets the packaging, the dimensions and the content of an open parcel and saves.</summary>
    /// <param name="parcel">The open parcel.</param>
    /// <param name="session">Its open session.</param>
    /// <param name="change">What changes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the parcel is saved.</returns>
    public Task UpdateAsync(ShipmentParcel parcel, PackingSession session, ParcelChange change, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(parcel);
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(change);
        return UpdateCoreAsync(parcel, session, change, cancellationToken);
    }

    /// <summary>Records the weight of an open parcel and saves.</summary>
    /// <param name="parcel">The open parcel.</param>
    /// <param name="session">Its open session.</param>
    /// <param name="weightKg">The weight from the scale or typed; ignored for the theoretical weight.</param>
    /// <param name="source">Where the weight comes from.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the parcel is saved.</returns>
    public Task WeighAsync(ShipmentParcel parcel, PackingSession session, decimal? weightKg, string source, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(parcel);
        ArgumentNullException.ThrowIfNull(session);
        return WeighCoreAsync(parcel, session, weightKg, source, cancellationToken);
    }

    /// <summary>Removes an open parcel and its content and saves.</summary>
    /// <param name="parcel">The open parcel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the parcel is removed.</returns>
    public async Task DeleteAsync(ShipmentParcel parcel, CancellationToken cancellationToken)
    {
        await RemoveWithContentAsync(parcel, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Removes an open parcel and its content; nothing is saved.</summary>
    /// <param name="parcel">The open parcel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the parcel is marked.</returns>
    public Task RemoveWithContentAsync(ShipmentParcel parcel, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(parcel);
        return RemoveCoreAsync(parcel, cancellationToken);
    }

    /// <summary>
    /// Closes a parcel: it needs content and a weight (the theoretical one when nobody weighed it), and gets its SSCC and its
    /// carrier label in the requested format. Saves.
    /// </summary>
    /// <param name="parcel">The open parcel.</param>
    /// <param name="session">Its open session.</param>
    /// <param name="labelFormat">"ZPL" or "PDF".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the parcel is closed.</returns>
    public Task CloseAsync(ShipmentParcel parcel, PackingSession session, string? labelFormat, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(parcel);
        ArgumentNullException.ThrowIfNull(session);
        return CloseCoreAsync(parcel, session, labelFormat, cancellationToken);
    }

    /// <summary>Computes the theoretical weight of a parcel: the unit weights of the content plus the tare of the packaging.</summary>
    /// <param name="parcel">The parcel.</param>
    /// <param name="session">Its session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the weight is set on the tracked parcel.</returns>
    public Task RefreshWeightAsync(ShipmentParcel parcel, PackingSession session, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(parcel);
        ArgumentNullException.ThrowIfNull(session);
        return RefreshCoreAsync(parcel, session, cancellationToken);
    }

    private async Task<ShipmentParcel> AddCoreAsync(PackingSession session, string? packagingTypeCode, CancellationToken cancellationToken)
    {
        var orderId = session.SalesOrderId ?? throw WmsErrors.PackingSessionWithoutOrder();
        PackagingType? type = null;
        if (packagingTypeCode is not null)
        {
            type = await catalog.FindAsync(packagingTypeCode, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PackingPackagingUnknown();
        }

        var sessionId = session.Id;
        var existing = await parcels.ListAsync(p => p.PackingSessionId == sessionId, cancellationToken).ConfigureAwait(false);
        var parcel = new ShipmentParcel(sessionId, orderId, existing.Count == 0 ? 1 : existing.Max(p => p.ParcelNumber) + 1);
        parcel.AssignCompany(session.CompanyId);
        parcel.Repack(type?.Code, type?.LengthCm, type?.WidthCm, type?.HeightCm);
        parcel.Compute(Math.Round(type?.TareKg ?? 0m, 3, MidpointRounding.AwayFromZero));
        await parcels.AddAsync(parcel, cancellationToken).ConfigureAwait(false);
        return parcel;
    }

    private async Task UpdateCoreAsync(ShipmentParcel parcel, PackingSession session, ParcelChange change, CancellationToken cancellationToken)
    {
        var code = parcel.PackagingTypeCode;
        var (length, width, height) = (parcel.LengthCm, parcel.WidthCm, parcel.HeightCm);
        if (change.PackagingTypeCode.HasValue)
        {
            code = change.PackagingTypeCode.Value;
            PackagingType? type = null;
            if (code is not null)
            {
                type = await catalog.FindAsync(code, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PackingPackagingUnknown();
            }

            (length, width, height) = (type?.LengthCm, type?.WidthCm, type?.HeightCm);
        }

        length = change.LengthCm.HasValue ? change.LengthCm.Value : length;
        width = change.WidthCm.HasValue ? change.WidthCm.Value : width;
        height = change.HeightCm.HasValue ? change.HeightCm.Value : height;
        parcel.Repack(code, length, width, height);
        parcels.Update(parcel);
        if (change.Items.HasValue)
        {
            await ReplaceItemsAsync(parcel, session, change.Items.Value ?? [], cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await RefreshCoreAsync(parcel, session, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task WeighCoreAsync(ShipmentParcel parcel, PackingSession session, decimal? weightKg, string source, CancellationToken cancellationToken)
    {
        if (string.Equals(source, WmsParcelWeightSources.Theoretical, StringComparison.Ordinal))
        {
            await RefreshCoreAsync(parcel, session, cancellationToken).ConfigureAwait(false);
            parcel.Weigh(parcel.TheoreticalWeightKg, WmsParcelWeightSources.Theoretical);
        }
        else
        {
            if (weightKg is not { } weight || weight <= 0m)
            {
                throw WmsErrors.PackingWeightRequired();
            }

            parcel.Weigh(Math.Round(weight, 3, MidpointRounding.AwayFromZero), source);
        }

        parcels.Update(parcel);
        session.Weigh();
        sessions.Update(session);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task RemoveCoreAsync(ShipmentParcel parcel, CancellationToken cancellationToken)
    {
        var parcelId = parcel.Id;
        foreach (var item in await parcelItems.ListAsync(i => i.ShipmentParcelId == parcelId, cancellationToken).ConfigureAwait(false))
        {
            parcelItems.Remove(item);
        }

        parcels.Remove(parcel);
    }

    private async Task CloseCoreAsync(ShipmentParcel parcel, PackingSession session, string? labelFormat, CancellationToken cancellationToken)
    {
        var parcelId = parcel.Id;
        if (!await parcelItems.AnyAsync(i => i.ShipmentParcelId == parcelId, cancellationToken).ConfigureAwait(false))
        {
            throw WmsErrors.PackingParcelEmpty();
        }

        await RefreshCoreAsync(parcel, session, cancellationToken).ConfigureAwait(false);
        var sscc = parcel.SsccCode ?? await ssccs.NextAsync(cancellationToken).ConfigureAwait(false);
        parcel.Seal(sscc, PackingWorkbenchRules.NormalizeLabelFormat(labelFormat), clock.UtcNow);
        await labels.StoreAsync(parcel, cancellationToken).ConfigureAwait(false);
        session.Resume();
        sessions.Update(session);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task RefreshCoreAsync(ShipmentParcel parcel, PackingSession session, CancellationToken cancellationToken)
    {
        var sessionLines = session.SalesOrderId is { } orderId
            ? (await lines.ReadAsync(session.PickingWaveId, orderId, session.Id, cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.SalesOrderLineId)
            : [];
        var type = parcel.PackagingTypeCode is { } code ? await catalog.FindAsync(code, cancellationToken).ConfigureAwait(false) : null;
        var weight = type?.TareKg ?? 0m;
        var parcelId = parcel.Id;
        foreach (var item in await parcelItems.ListAsync(i => i.ShipmentParcelId == parcelId, cancellationToken).ConfigureAwait(false))
        {
            var unit = item.SalesOrderItemId is { } line && sessionLines.TryGetValue(line, out var row) ? row.UnitWeightKg : 0m;
            weight += item.Quantity * unit;
        }

        parcel.Compute(Math.Round(weight, 3, MidpointRounding.AwayFromZero));
        parcels.Update(parcel);
    }

    private async Task<Dictionary<Guid, decimal>> PackedElsewhereAsync(Guid sessionId, Guid parcelId, CancellationToken cancellationToken)
    {
        var others = (await parcels.ListAsync(p => p.PackingSessionId == sessionId && p.Id != parcelId, cancellationToken).ConfigureAwait(false)).Select(p => p.Id).ToList();
        var packed = new Dictionary<Guid, decimal>();
        foreach (var item in await parcelItems.ListAsync(i => others.Contains(i.ShipmentParcelId), cancellationToken).ConfigureAwait(false))
        {
            if (item.SalesOrderItemId is { } line)
            {
                packed[line] = packed.GetValueOrDefault(line) + item.Quantity;
            }
        }

        return packed;
    }

    private async Task ReplaceItemsAsync(ShipmentParcel parcel, PackingSession session, IReadOnlyList<ParcelItemInput> inputs, CancellationToken cancellationToken)
    {
        var orderId = session.SalesOrderId ?? throw WmsErrors.PackingSessionWithoutOrder();
        var rows = (await lines.ReadAsync(session.PickingWaveId, orderId, session.Id, cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.SalesOrderLineId);
        var others = await PackedElsewhereAsync(session.Id, parcel.Id, cancellationToken).ConfigureAwait(false);
        var requested = new Dictionary<Guid, decimal>();
        foreach (var input in inputs)
        {
            var lineId = input.SalesOrderLineId.Value!.Value;
            if (!rows.ContainsKey(lineId))
            {
                throw WmsErrors.PackingLineNotPackable();
            }

            requested[lineId] = requested.GetValueOrDefault(lineId) + InventoryMath.Quantity(input.Quantity.Value!.Value);
        }

        foreach (var (lineId, quantity) in requested)
        {
            var room = rows[lineId].Picked - others.GetValueOrDefault(lineId);
            if (quantity > room)
            {
                throw WmsErrors.PackingOverPacked(rows[lineId].Sku, room);
            }
        }

        var parcelId = parcel.Id;
        foreach (var old in await parcelItems.ListAsync(i => i.ShipmentParcelId == parcelId, cancellationToken).ConfigureAwait(false))
        {
            parcelItems.Remove(old);
        }

        foreach (var input in inputs)
        {
            var line = rows[input.SalesOrderLineId.Value!.Value];
            var item = new ShipmentParcelItem(parcelId, line.ProductId, InventoryMath.Quantity(input.Quantity.Value!.Value));
            item.AssignCompany(parcel.CompanyId);
            item.Serve(line.SalesOrderLineId);
            item.FromLot(input.LotId.Value);
            await parcelItems.AddAsync(item, cancellationToken).ConfigureAwait(false);
        }
    }
}
