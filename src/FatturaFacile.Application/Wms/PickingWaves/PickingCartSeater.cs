// <copyright file="PickingCartSeater.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Takes carts for cluster waves and gives them back.</summary>
/// <param name="carts">The carts.</param>
/// <param name="slots">The compartments.</param>
public sealed class PickingCartSeater(IRepository<PickingCart> carts, IRepository<PickingCartSlot> slots)
{
    /// <summary>Loads a free cart of the warehouse.</summary>
    /// <param name="cartId">The cart.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The free cart.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The cart is missing or not available.</exception>
    public async Task<PickingCart> LoadFreeAsync(Guid? cartId, Guid warehouseId, CancellationToken cancellationToken)
    {
        var cart = cartId is { } id ? await carts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var own = cart is not null && cart.WarehouseId == warehouseId ? cart : throw WmsErrors.PickingWaveCartRequired();
        return string.Equals(own.Status, WmsCartStatuses.Available, StringComparison.Ordinal)
            ? own
            : throw WmsErrors.PickingWaveCartNotAvailable(own.Code);
    }

    /// <summary>Puts the orders in the compartments of the cart, in sequence.</summary>
    /// <param name="cart">The cart.</param>
    /// <param name="orders">The orders of the wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The compartment of every sales order.</returns>
    public Task<IReadOnlyDictionary<Guid, Guid>> SeatAsync(PickingCart cart, IReadOnlyList<PickingWaveOrder> orders, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(cart);
        ArgumentNullException.ThrowIfNull(orders);
        return SeatCoreAsync(cart, orders, cancellationToken);
    }

    /// <summary>Gives a cart back.</summary>
    /// <param name="cartId">The cart, if the wave has one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task VacateAsync(Guid? cartId, CancellationToken cancellationToken)
    {
        if (cartId is not { } id || await carts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is not { } cart)
        {
            return;
        }

        foreach (var slot in await slots.ListAsync(s => s.PickingCartId == id && s.CurrentWaveOrderId != null, cancellationToken).ConfigureAwait(false))
        {
            slot.Carry(waveOrderId: null);
            slots.Update(slot);
        }

        cart.Vacate();
        carts.Update(cart);
    }

    private async Task<IReadOnlyDictionary<Guid, Guid>> SeatCoreAsync(PickingCart cart, IReadOnlyList<PickingWaveOrder> orders, CancellationToken cancellationToken)
    {
        var cartId = cart.Id;
        var free = (await slots.ListAsync(s => s.PickingCartId == cartId, cancellationToken).ConfigureAwait(false)).OrderBy(s => s.SlotNumber).ToList();
        if (free.Count < orders.Count)
        {
            throw WmsErrors.PickingWaveCartTooSmall(free.Count, orders.Count);
        }

        var seated = new Dictionary<Guid, Guid>();
        foreach (var (order, slot) in orders.OrderBy(o => o.SequenceNo).Zip(free))
        {
            order.Seat(slot.Id, slot.SlotCode);
            slot.Carry(order.Id);
            slots.Update(slot);
            seated[order.SalesOrderId] = slot.Id;
        }

        cart.Occupy();
        carts.Update(cart);
        return seated;
    }
}
