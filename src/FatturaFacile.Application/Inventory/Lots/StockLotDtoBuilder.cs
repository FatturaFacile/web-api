// <copyright file="StockLotDtoBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Builds the DTOs of stock lots: it loads, for a whole set of lots at once, their items, suppliers, stock per bin and serial
/// numbers.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="contacts">The contacts (suppliers).</param>
/// <param name="quants">The stock records.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="directory">The bin directory.</param>
/// <param name="clock">The clock.</param>
public sealed class StockLotDtoBuilder(
    IRepository<StockItem> items,
    IRepository<Contact> contacts,
    IRepository<StockQuant> quants,
    IRepository<StockSerialNumber> serials,
    StockLotBinDirectory directory,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Builds the DTOs of lots.
    /// </summary>
    /// <param name="lots">The lots.</param>
    /// <param name="includeSerials">Whether to list the serial numbers of each lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs, in the order of the lots.</returns>
    public Task<IReadOnlyList<StockLotDto>> BuildAsync(IReadOnlyList<StockLot> lots, bool includeSerials, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lots);
        return BuildCoreAsync(lots, includeSerials, cancellationToken);
    }

    /// <summary>
    /// Builds the DTO of one lot.
    /// </summary>
    /// <param name="lot">The lot.</param>
    /// <param name="includeSerials">Whether to list the serial numbers of the lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public async Task<StockLotDto> BuildOneAsync(StockLot lot, bool includeSerials, CancellationToken cancellationToken)
    {
        var built = await BuildCoreAsync([lot], includeSerials, cancellationToken).ConfigureAwait(false);
        return built[0];
    }

    private static StockLotQuantDto ToQuant(StockQuant quant, IReadOnlyDictionary<Guid, StockLotBinInfo> bins)
    {
        _ = bins.TryGetValue(quant.WarehouseBinId, out var bin);
        return new StockLotQuantDto(quant.Id, quant.WarehouseBinId, bin?.Barcode, bin?.Code, bin?.WarehouseId, bin?.WarehouseName, quant.QuantityOnHand, quant.QuantityReserved, quant.QuantityOnHand - quant.QuantityReserved);
    }

    private async Task<IReadOnlyList<StockLotDto>> BuildCoreAsync(IReadOnlyList<StockLot> lots, bool includeSerials, CancellationToken cancellationToken)
    {
        if (lots.Count == 0)
        {
            return [];
        }

        var lotIds = lots.Select(l => l.Id).ToArray();
        var itemIds = lots.Select(l => l.StockItemId).Distinct().ToArray();
        var supplierIds = lots.Select(l => l.SupplierId).OfType<Guid>().Distinct().ToArray();
        var itemById = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var supplierById = supplierIds.Length == 0
            ? []
            : (await contacts.ListAsync(c => supplierIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var stock = (await quants.ListAsync(q => q.LotId != null && lotIds.Contains(q.LotId.Value), cancellationToken).ConfigureAwait(false)).ToLookup(q => q.LotId!.Value);
        var binIds = stock.SelectMany(g => g).Select(q => q.WarehouseBinId).Distinct().ToArray();
        var bins = await directory.DescribeAsync(binIds, cancellationToken).ConfigureAwait(false);
        var serialsOf = includeSerials
            ? (await serials.ListAsync(s => s.LotId != null && lotIds.Contains(s.LotId.Value), cancellationToken).ConfigureAwait(false)).ToLookup(s => s.LotId!.Value)
            : null;
        var today = DateOnly.FromDateTime(clock.UtcNow);

        var result = new List<StockLotDto>(lots.Count);
        foreach (var lot in lots)
        {
            var lotStock = stock[lot.Id].OrderBy(q => q.Id).ToList();
            var onHand = lotStock.Sum(q => q.QuantityOnHand);
            var reserved = lotStock.Sum(q => q.QuantityReserved);
            var item = itemById.GetValueOrDefault(lot.StockItemId);
            var supplier = lot.SupplierId is { } supplierId ? supplierById.GetValueOrDefault(supplierId) : null;
            var supplierName = supplier is null || string.IsNullOrWhiteSpace(supplier.DisplayName) ? null : supplier.DisplayName;
            IReadOnlyList<StockLotSerialDto>? serialRows = null;
            if (serialsOf is not null)
            {
                serialRows = [.. serialsOf[lot.Id].OrderBy(s => s.SerialNumber, StringComparer.Ordinal).Select(StockLotSerialDto.From)];
            }

            result.Add(new StockLotDto(
                lot.Id,
                lot.StockItemId,
                lot.ProductId,
                lot.LotNumber,
                lot.LotLevel,
                lot.SupplierLotNumber,
                lot.SupplierId,
                lot.ManufacturingDate,
                lot.ProductionDate ?? lot.ManufacturingDate,
                lot.ExpirationDate,
                lot.BestBeforeDate,
                lot.RemovalAlertDate,
                lot.SerialOrSscc,
                lot.QuarantinedAt,
                lot.QuarantineReason,
                lot.QuarantineLocationId,
                lot.ReceivedAt is { } received ? DateOnly.FromDateTime(received) : null,
                lot.IsQuarantined,
                lot.EffectiveComplianceStatus(today),
                lot.BlockReason,
                lot.BlockedAt,
                lot.BlockedBy,
                lot.CertificationScheme,
                lot.CertificationReference,
                lot.CertificationDate,
                lot.CoaReference,
                lot.CoaOriginalName,
                lot.HasCoa,
                lot.Notes,
                item?.Sku,
                item?.Name,
                supplierName,
                onHand,
                onHand - reserved,
                [.. lotStock.Select(q => ToQuant(q, bins))],
                serialRows,
                lot.CreatedAt));
        }

        return result;
    }
}
