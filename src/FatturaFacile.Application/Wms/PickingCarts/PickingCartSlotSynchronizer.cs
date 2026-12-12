// <copyright file="PickingCartSlotSynchronizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// Keeps one scannable compartment per slot of a cart, named after the cart (Laravel "PickingCartService::syncSlots").
/// </summary>
/// <param name="slots">The compartments.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class PickingCartSlotSynchronizer(IRepository<PickingCartSlot> slots, ITenantProvider tenants)
{
    /// <summary>
    /// Creates the missing compartments, relabels the existing ones and removes those past the slot count.
    /// </summary>
    /// <param name="cart">The cart, already saved.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are staged (the caller saves them).</returns>
    public Task SyncAsync(PickingCart cart, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(cart);
        return SyncCoreAsync(cart, cancellationToken);
    }

    /// <summary>
    /// Removes every compartment of a cart.
    /// </summary>
    /// <param name="cart">The cart.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the removals are staged (the caller saves them).</returns>
    public Task RemoveAllAsync(PickingCart cart, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(cart);
        return RemoveAllCoreAsync(cart, cancellationToken);
    }

    private static string Suffix(int number) => number.ToString("00", CultureInfo.InvariantCulture);

    private async Task SyncCoreAsync(PickingCart cart, CancellationToken cancellationToken)
    {
        var existing = await slots.ListAsync(s => s.PickingCartId == cart.Id, cancellationToken).ConfigureAwait(false);
        foreach (var stale in existing.Where(s => s.SlotNumber > cart.SlotCount))
        {
            slots.Remove(stale);
        }

        var byNumber = existing.Where(s => s.SlotNumber <= cart.SlotCount).ToDictionary(s => s.SlotNumber);
        for (var number = 1; number <= cart.SlotCount; number++)
        {
            var code = cart.Code + "-" + Suffix(number);
            var barcode = cart.Barcode + "-" + Suffix(number);
            if (byNumber.TryGetValue(number, out var slot))
            {
                slot.Relabel(code, barcode);
                slots.Update(slot);
                continue;
            }

            var created = new PickingCartSlot(cart.Id, number, code, barcode);
            created.AssignTenant(tenants.TenantId);
            await slots.AddAsync(created, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task RemoveAllCoreAsync(PickingCart cart, CancellationToken cancellationToken)
    {
        foreach (var slot in await slots.ListAsync(s => s.PickingCartId == cart.Id, cancellationToken).ConfigureAwait(false))
        {
            slots.Remove(slot);
        }
    }
}
