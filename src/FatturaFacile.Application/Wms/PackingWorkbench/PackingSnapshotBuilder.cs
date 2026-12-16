// <copyright file="PackingSnapshotBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Presents packing sessions and parcels: the order, what is left to pack by line, the parcels and the next order of the wave
/// (Laravel "PackingSessionResource" and "PackingWorkbenchService::snapshot").
/// </summary>
/// <param name="mapper">The mapper.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="waveOrders">The orders of the waves.</param>
/// <param name="parcels">The parcels.</param>
/// <param name="parcelItems">The content of the parcels.</param>
/// <param name="lines">The packing lines.</param>
/// <param name="catalog">The packaging catalogue.</param>
/// <param name="resolver">The scan resolver, which finds the next order of a wave.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One read model per part of a session.")]
public sealed class PackingSnapshotBuilder(
    IMapper mapper,
    IRepository<SalesOrder> orders,
    IRepository<Contact> contacts,
    IRepository<PickingWaveOrder> waveOrders,
    IRepository<ShipmentParcel> parcels,
    IRepository<ShipmentParcelItem> parcelItems,
    PackingLineReader lines,
    PackagingCatalog catalog,
    PackingScanResolver resolver)
{
    /// <summary>Presents a session in full.</summary>
    /// <param name="session">The session.</param>
    /// <param name="resolvedVia">What the scan matched, for the scan route.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The session with its order, lines, packaging types, next order and parcels.</returns>
    public Task<PackingSessionDto> DetailAsync(PackingSession session, string? resolvedVia, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        return DetailCoreAsync(session, resolvedVia, cancellationToken);
    }

    /// <summary>Presents sessions for a list: the head and the parcels, without the content.</summary>
    /// <param name="sessions">The sessions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list view of the sessions.</returns>
    public Task<IReadOnlyList<PackingSessionDto>> HeadsAsync(IReadOnlyList<PackingSession> sessions, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sessions);
        return HeadsCoreAsync(sessions, cancellationToken);
    }

    /// <summary>Presents a parcel with its content.</summary>
    /// <param name="parcel">The parcel to present.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parcel with its content lines.</returns>
    public Task<ShipmentParcelDto> ParcelAsync(ShipmentParcel parcel, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(parcel);
        return ParcelCoreAsync(parcel, cancellationToken);
    }

    /// <summary>Presents the order a session packs.</summary>
    /// <param name="orderId">The sales order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order, or null when it is gone.</returns>
    public async Task<PackingOrderDto?> OrderAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false);
        return order is null
            ? null
            : new PackingOrderDto(order.Id, order.OrderNumber, await CustomerAsync(order, cancellationToken).ConfigureAwait(false), PackingWorkbenchRules.AddressLines(order.ShippingAddress), order.ShippingMethod);
    }

    /// <summary>Gets the name of the customer of an order.</summary>
    /// <param name="order">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The name, empty when the contact is gone.</returns>
    public Task<string> CustomerAsync(SalesOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return CustomerCoreAsync(order, cancellationToken);
    }

    /// <summary>Finds the next order of the wave of a session that waits to be packed.</summary>
    /// <param name="session">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order, or null for a session outside a wave or a wave with nothing waiting.</returns>
    public Task<PackingNextOrderDto?> NextOrderAsync(PackingSession session, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        return NextOrderCoreAsync(session, cancellationToken);
    }

    private async Task<string> CustomerCoreAsync(SalesOrder order, CancellationToken cancellationToken) =>
        (await contacts.GetByIdAsync(order.ContactId, cancellationToken).ConfigureAwait(false))?.DisplayName ?? string.Empty;

    private async Task<PackingNextOrderDto?> NextOrderCoreAsync(PackingSession session, CancellationToken cancellationToken)
    {
        if (session.PickingWaveId is not { } waveId)
        {
            return null;
        }

        var next = await resolver.NextOfWaveAsync(waveId, session.SalesOrderId, cancellationToken).ConfigureAwait(false);
        if (next is null)
        {
            return null;
        }

        var number = (await orders.GetByIdAsync(next.SalesOrderId, cancellationToken).ConfigureAwait(false))?.OrderNumber ?? string.Empty;
        return new PackingNextOrderDto(next.Id, next.SalesOrderId, number, next.ToteBarcode, next.CartSlotCode);
    }

    private async Task<ShipmentParcelDto> ParcelCoreAsync(ShipmentParcel parcel, CancellationToken cancellationToken)
    {
        var parcelId = parcel.Id;
        var items = await parcelItems.ListAsync(i => i.ShipmentParcelId == parcelId, cancellationToken).ConfigureAwait(false);
        return mapper.Map<ShipmentParcelDto>(parcel) with { Items = [.. items.OrderBy(i => i.Id).Select(mapper.Map<ParcelItemDto>)] };
    }

    private async Task<IReadOnlyList<PackingSessionDto>> HeadsCoreAsync(IReadOnlyList<PackingSession> sessions, CancellationToken cancellationToken)
    {
        var ids = sessions.Select(s => s.Id).ToList();
        var rows = (await parcels.ListAsync(p => ids.Contains(p.PackingSessionId), cancellationToken).ConfigureAwait(false)).ToLookup(p => p.PackingSessionId);
        return
        [
            .. sessions.Select(s => mapper.Map<PackingSessionDto>(s) with
            {
                Parcels = [.. rows[s.Id].OrderBy(p => p.ParcelNumber).Select(mapper.Map<ShipmentParcelDto>)],
            }),
        ];
    }

    private async Task<PackingSessionDto> DetailCoreAsync(PackingSession session, string? resolvedVia, CancellationToken cancellationToken)
    {
        var order = session.SalesOrderId is { } orderId ? await OrderAsync(orderId, cancellationToken).ConfigureAwait(false) : null;
        var waveOrder = session.PickingWaveId is { } waveId && session.SalesOrderId is { } sales
            ? (await waveOrders.ListAsync(o => o.PickingWaveId == waveId && o.SalesOrderId == sales, cancellationToken).ConfigureAwait(false)).OrderBy(o => o.Id).FirstOrDefault()
            : null;
        var sessionLines = session.SalesOrderId is { } lineOrder
            ? await lines.ReadAsync(session.PickingWaveId, lineOrder, session.Id, cancellationToken).ConfigureAwait(false)
            : [];
        var types = (await catalog.AllAsync(cartonizableOnly: false, cancellationToken).ConfigureAwait(false))
            .Select(t => new PackagingTypeDto(t.Code, t.Name, t.TareKg, t.LengthCm, t.WidthCm, t.HeightCm, t.MaxWeightKg, t.Source))
            .ToList();
        var sessionId = session.Id;
        var rows = (await parcels.ListAsync(p => p.PackingSessionId == sessionId, cancellationToken).ConfigureAwait(false)).OrderBy(p => p.ParcelNumber).ToList();
        var presented = new List<ShipmentParcelDto>(rows.Count);
        foreach (var row in rows)
        {
            presented.Add(await ParcelCoreAsync(row, cancellationToken).ConfigureAwait(false));
        }

        return mapper.Map<PackingSessionDto>(session) with
        {
            ResolvedVia = resolvedVia,
            Order = order,
            WaveOrder = waveOrder is null ? null : new PackingWaveOrderDto(waveOrder.Id, waveOrder.ToteBarcode, waveOrder.CartSlotCode, waveOrder.Status),
            Lines = sessionLines,
            PackagingTypes = types,
            NextOrder = await NextOrderCoreAsync(session, cancellationToken).ConfigureAwait(false),
            Parcels = presented,
        };
    }
}
