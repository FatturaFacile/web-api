// <copyright file="StockSerialDtoBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Repairs;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Builds the DTOs of serial numbers with the names of their item, lot, warehouse, bin and customer.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="lots">The lots.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="bins">The bins.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="clock">The clock.</param>
public sealed class StockSerialDtoBuilder(
    IRepository<StockItem> items,
    IRepository<StockLot> lots,
    IRepository<Warehouse> warehouses,
    IRepository<WarehouseBin> bins,
    IRepository<Contact> contacts,
    IDateTimeProvider clock)
{
    /// <summary>
    /// The warranty period of a serial number that has none entered, in months.
    /// </summary>
    public const int DefaultWarrantyMonths = 24;

    /// <summary>
    /// Builds the DTOs of serial numbers, in the order given.
    /// </summary>
    /// <param name="serials">The serial numbers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs.</returns>
    public Task<IReadOnlyList<StockSerialDto>> BuildAsync(IReadOnlyList<StockSerialNumber> serials, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(serials);
        return BuildCoreAsync(serials, cancellationToken);
    }

    /// <summary>
    /// Builds the DTO of one serial number.
    /// </summary>
    /// <param name="serial">The serial number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public async Task<StockSerialDto> BuildOneAsync(StockSerialNumber serial, CancellationToken cancellationToken) =>
        (await BuildAsync([serial], cancellationToken).ConfigureAwait(false))[0];

    /// <summary>
    /// Gets the display name of a contact: the company name, or else the first and last name.
    /// </summary>
    /// <param name="contact">The contact.</param>
    /// <returns>The name, or <see langword="null"/> when the contact has none.</returns>
    internal static string? NameOf(Contact contact)
    {
        ArgumentNullException.ThrowIfNull(contact);
        if (!string.IsNullOrWhiteSpace(contact.CompanyName))
        {
            return contact.CompanyName;
        }

        var person = $"{contact.FirstName} {contact.LastName}".Trim();
        return person.Length == 0 ? null : person;
    }

    private static string? Lookup(IReadOnlyDictionary<Guid, string?> names, Guid? id) =>
        id is { } key && names.TryGetValue(key, out var name) ? name : null;

    private static StockSerialDto Map(StockSerialNumber serial, StockItem? item, WarrantyStatusDto warranty, SerialNames names)
    {
        var warrantyActive = string.Equals(warranty.Status, RepairWarranty.Active, StringComparison.Ordinal);
        return new StockSerialDto(
            serial.Id,
            serial.StockItemId,
            item?.ProductId,
            serial.LotId,
            serial.LotId,
            serial.SerialNumber,
            serial.Status,
            serial.ComplianceStatus ?? StockLot.ComplianceReleased,
            serial.IsRestricted,
            serial.BlockReason,
            serial.BlockedAt,
            serial.BlockedBy,
            serial.CurrentWarehouseId,
            serial.CurrentWarehouseBinId,
            serial.CurrentWarehouseBinId,
            serial.WarrantyMonths ?? DefaultWarrantyMonths,
            serial.WarrantyStartDate,
            serial.WarrantyEndDate,
            warrantyActive,
            warrantyActive ? warranty.DaysLeft : null,
            serial.WarrantyTerms,
            serial.ContactId,
            serial.SalesDeliveryNoteId,
            serial.InvoiceId,
            serial.PurchaseDate,
            serial.PurchaseValue,
            serial.PurchaseCurrency,
            serial.Notes,
            item?.Sku,
            item?.Name,
            names.Lot,
            names.Warehouse,
            names.Bin,
            names.Customer,
            serial.CreatedAt);
    }

    private async Task<IReadOnlyList<StockSerialDto>> BuildCoreAsync(IReadOnlyList<StockSerialNumber> serials, CancellationToken cancellationToken)
    {
        if (serials.Count == 0)
        {
            return [];
        }

        var itemIds = serials.Select(s => s.StockItemId).Distinct().ToArray();
        var lotIds = serials.Where(s => s.LotId != null).Select(s => s.LotId!.Value).Distinct().ToArray();
        var warehouseIds = serials.Where(s => s.CurrentWarehouseId != null).Select(s => s.CurrentWarehouseId!.Value).Distinct().ToArray();
        var binIds = serials.Where(s => s.CurrentWarehouseBinId != null).Select(s => s.CurrentWarehouseBinId!.Value).Distinct().ToArray();
        var contactIds = serials.Where(s => s.ContactId != null).Select(s => s.ContactId!.Value).Distinct().ToArray();
        var itemById = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var lotById = (await lots.ListAsync(l => lotIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id, l => (string?)l.LotNumber);
        var warehouseById = (await warehouses.ListAsync(w => warehouseIds.Contains(w.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(w => w.Id, w => (string?)w.Name);
        var binById = (await bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.Id, b => (string?)b.Code);
        var contactById = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, NameOf);
        var today = DateOnly.FromDateTime(clock.UtcNow);

        var result = new List<StockSerialDto>(serials.Count);
        foreach (var serial in serials)
        {
            _ = itemById.TryGetValue(serial.StockItemId, out var item);
            var names = new SerialNames(
                Lookup(lotById, serial.LotId),
                Lookup(warehouseById, serial.CurrentWarehouseId),
                Lookup(binById, serial.CurrentWarehouseBinId),
                Lookup(contactById, serial.ContactId));
            result.Add(Map(serial, item, RepairWarranty.StatusOf(serial, today), names));
        }

        return result;
    }

    private sealed record SerialNames(string? Lot, string? Warehouse, string? Bin, string? Customer);
}
