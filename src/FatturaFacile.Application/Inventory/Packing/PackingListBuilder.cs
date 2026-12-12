// <copyright file="PackingListBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// Turns what a pick list picked into packages (the legacy "PackingListService"). Without instructions each item fills its own cartons,
/// and the cartons their pallets, following the item master; the packages of a request describe a mixed packing instead. The weights go
/// up to the packing list and, when one is linked, to the delivery note.
/// </summary>
/// <param name="lines">The pick lines.</param>
/// <param name="items">The stock items.</param>
/// <param name="packingLists">The packing lists.</param>
/// <param name="packages">The packages.</param>
/// <param name="contents">The package contents.</param>
/// <param name="notes">The delivery notes.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The builder reads the pick list and writes the packing list, its packages and their contents.")]
public sealed class PackingListBuilder(
    IRepository<StockPickLine> lines,
    IRepository<StockItem> items,
    IRepository<StockPackingList> packingLists,
    IRepository<StockPackage> packages,
    IRepository<StockPackageItem> contents,
    IRepository<DeliveryNote> notes,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
{
    private const int WeightDecimals = 3;
    private const int VolumeDecimals = 5;

    /// <summary>
    /// Packs a pick list; nothing is saved.
    /// </summary>
    /// <param name="list">The tracked pick list.</param>
    /// <param name="deliveryNoteId">The delivery note to link, if any.</param>
    /// <param name="instructions">The packages of a mixed packing, or <see langword="null"/> to pack by the item master.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The packing list, tracked for insertion.</returns>
    /// <exception cref="BusinessRuleViolationException">The list is packed already, nothing was picked, or the packages do not match what was picked.</exception>
    public Task<StockPackingList> PackAsync(StockPickList list, Guid? deliveryNoteId, IReadOnlyList<PackedPackage>? instructions, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(list);
        return PackCoreAsync(list, deliveryNoteId, instructions, cancellationToken);
    }

    private static decimal Truncate(decimal value, int decimals) => Math.Round(value, decimals, MidpointRounding.ToZero);

    private static string Code(char prefix, int length) => prefix + "-" + Convert.ToHexString(Guid.NewGuid().ToByteArray())[..length];

    private async Task<StockPackingList> PackCoreAsync(StockPickList list, Guid? deliveryNoteId, IReadOnlyList<PackedPackage>? instructions, CancellationToken cancellationToken)
    {
        var listId = list.Id;
        if (await packingLists.AnyAsync(p => p.StockPickListId == listId, cancellationToken).ConfigureAwait(false))
        {
            throw InventoryShipmentErrors.AlreadyPackedList(list.PickListNumber);
        }

        var picked = await PickedAsync(listId, cancellationToken).ConfigureAwait(false);
        if (picked.Count == 0)
        {
            throw InventoryShipmentErrors.NothingPickedOn(list.PickListNumber);
        }

        var now = clock.UtcNow;
        var number = "PACK-" + now.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "-" + Convert.ToHexString(Guid.NewGuid().ToByteArray())[..6];
        var packing = new StockPackingList(listId, number, currentUser.UserId, now);
        packing.LinkDeliveryNote(deliveryNoteId);
        await packingLists.AddAsync(packing, cancellationToken).ConfigureAwait(false);

        var created = new List<StockPackage>();
        if (instructions is null)
        {
            await PackByMasterDataAsync(packing, picked, created, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await PackAsInstructedAsync(packing, picked, instructions, created, cancellationToken).ConfigureAwait(false);
        }

        await TotalUpAsync(packing, created, picked, deliveryNoteId, cancellationToken).ConfigureAwait(false);
        return packing;
    }

    private async Task<List<PickedGoods>> PickedAsync(Guid listId, CancellationToken cancellationToken)
    {
        var picked = (await lines.ListAsync(l => l.StockPickListId == listId && l.QuantityPicked > 0m, cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.SequenceNumber)
            .GroupBy(l => (l.StockItemId, l.LotId))
            .ToList();
        var itemIds = picked.Select(g => g.Key.StockItemId).Distinct().ToArray();
        var stock = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        return [.. picked.Select(g => new PickedGoods(stock[g.Key.StockItemId], g.Key.LotId, InventoryMath.Quantity(g.Sum(l => l.QuantityPicked))))];
    }

    private async Task PackByMasterDataAsync(StockPackingList packing, List<PickedGoods> picked, List<StockPackage> created, CancellationToken cancellationToken)
    {
        foreach (var goods in picked)
        {
            var item = goods.Item;
            var remaining = goods.Quantity;
            if (item.UnitsPerCarton is not { } perCarton || perCarton <= 0)
            {
                created.Add(await AddPackageAsync(packing, StockPackage.Box, 0m, [new PackedContent(goods.Item, goods.LotId, remaining)], parent: null, cancellationToken).ConfigureAwait(false));
                continue;
            }

            StockPackage? pallet = null;
            var cartons = (int)Math.Ceiling(remaining / perCarton);
            for (var cartonIndex = 0; cartonIndex < cartons; cartonIndex++)
            {
                if (item.CartonsPerPallet is { } perPallet && perPallet > 0 && cartonIndex % perPallet == 0)
                {
                    pallet = await AddPackageAsync(packing, StockPackage.Pallet, item.PalletTareKg ?? 0m, [], parent: null, cancellationToken).ConfigureAwait(false);
                    created.Add(pallet);
                }

                var content = Math.Min(perCarton, InventoryMath.Quantity(remaining - (cartonIndex * perCarton)));
                created.Add(await AddPackageAsync(packing, StockPackage.Carton, item.CartonTareKg ?? 0m, [new PackedContent(item, goods.LotId, content)], pallet, cancellationToken).ConfigureAwait(false));
            }
        }
    }

    private async Task PackAsInstructedAsync(StockPackingList packing, List<PickedGoods> picked, IReadOnlyList<PackedPackage> instructions, List<StockPackage> created, CancellationToken cancellationToken)
    {
        var left = picked.ToDictionary(p => (p.Item.Id, p.LotId), p => p);
        var remaining = picked.ToDictionary(p => (p.Item.Id, p.LotId), p => p.Quantity);
        foreach (var instruction in instructions)
        {
            var packed = new List<PackedContent>();
            foreach (var content in instruction.Contents)
            {
                var key = (content.StockItemId, content.LotId);
                var quantity = InventoryMath.Quantity(content.Quantity);
                if (!remaining.TryGetValue(key, out var available) || quantity > available)
                {
                    throw InventoryShipmentErrors.PackageHoldsTooMuch();
                }

                remaining[key] = InventoryMath.Quantity(available - quantity);
                packed.Add(new PackedContent(left[key].Item, content.LotId, quantity));
            }

            created.Add(await AddPackageAsync(packing, instruction.PackageType, instruction.TareWeightKg, packed, parent: null, cancellationToken).ConfigureAwait(false));
        }

        if (remaining.Values.Any(q => q > 0m))
        {
            throw InventoryShipmentErrors.GoodsInNoPackage();
        }
    }

    private async Task<StockPackage> AddPackageAsync(StockPackingList packing, string type, decimal tare, IReadOnlyList<PackedContent> packed, StockPackage? parent, CancellationToken cancellationToken)
    {
        var package = new StockPackage(packing.Id, parent?.Id, Code(char.ToUpperInvariant(type[0]), 10), type, Truncate(tare, WeightDecimals));
        var net = 0m;
        foreach (var content in packed)
        {
            var weight = Truncate(content.Quantity * (content.Item.NetWeightKg ?? content.Item.WeightKg ?? 0m), WeightDecimals);
            net += weight;
            await contents.AddAsync(new StockPackageItem(package.Id, content.Item.Id, content.LotId, content.Quantity, weight), cancellationToken).ConfigureAwait(false);
        }

        package.SetNetWeight(net);
        await packages.AddAsync(package, cancellationToken).ConfigureAwait(false);
        return package;
    }

    private async Task TotalUpAsync(StockPackingList packing, List<StockPackage> created, List<PickedGoods> picked, Guid? deliveryNoteId, CancellationToken cancellationToken)
    {
        var topLevel = created.Count(p => p.ParentPackageId is null);
        var net = created.Sum(p => p.NetWeightKg);
        var tare = created.Sum(p => p.TareWeightKg);
        var gross = net + tare;
        var volume = Truncate(picked.Sum(p => p.Quantity * (p.Item.VolumeM3 ?? 0m)), VolumeDecimals);
        packing.SetTotals(
            topLevel,
            gross,
            net,
            volume,
            created.Count(p => string.Equals(p.PackageType, StockPackage.Carton, StringComparison.Ordinal)),
            created.Count(p => string.Equals(p.PackageType, StockPackage.Pallet, StringComparison.Ordinal)));
        if (deliveryNoteId is { } noteId && await notes.GetByIdAsync(noteId, cancellationToken).ConfigureAwait(false) is { } note)
        {
            note.SetTransportDetails(transportReason: null, goodsAppearance: null, packagesCount: Math.Max(1, topLevel));
            note.SetWeights(grossWeightKg: gross, netWeightKg: net);
            notes.Update(note);
        }

    }
}
