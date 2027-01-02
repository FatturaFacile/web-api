// <copyright file="AsnWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Checks and writes the content of a draft notice. The same line rules apply when the draft is submitted.
/// </summary>
/// <param name="store">The notices.</param>
/// <param name="orders">The order repositories.</param>
/// <param name="quantities">The open quantities.</param>
/// <param name="itemIndex">The stock items behind the order lines.</param>
/// <param name="context">The clock and unit of work.</param>
public sealed class AsnWriter(AsnStore store, OrderCollaborationStore orders, AsnQuantityCalculator quantities, OrderLineItemIndex itemIndex, SupplierPortalContext context)
{
    /// <summary>Applies the quantity, lot and expiry rules to the lines of a notice against the order as it is now.</summary>
    /// <param name="order">The order.</param>
    /// <param name="asnId">The notice, whose own quantities do not count.</param>
    /// <param name="lines">The lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order lines of the order, by id.</returns>
    public Task<IReadOnlyDictionary<Guid, PurchaseOrderLine>> CheckAsync(PurchaseOrder order, Guid asnId, IReadOnlyList<AsnLineInput> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(lines);
        return CheckCoreAsync(order, asnId, lines, cancellationToken);
    }

    /// <summary>Replaces the header, lines and logistic units of a draft. The caller holds a transaction.</summary>
    /// <param name="asn">The draft.</param>
    /// <param name="order">Its order.</param>
    /// <param name="input">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task WriteAsync(SupplierAsn asn, PurchaseOrder order, AsnInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(asn);
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(input);
        return WriteCoreAsync(asn, order, input, cancellationToken);
    }

    /// <summary>Removes the logistic units of a notice, so that their codes can be used again.</summary>
    /// <param name="asnId">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task ReleaseUnitsAsync(Guid asnId, CancellationToken cancellationToken)
    {
        foreach (var packed in await store.UnitLines.ListAsync(l => l.AsnId == asnId, cancellationToken).ConfigureAwait(false))
        {
            store.UnitLines.Remove(packed);
        }

        foreach (var unit in await store.Units.ListAsync(u => u.AsnId == asnId, cancellationToken).ConfigureAwait(false))
        {
            store.Units.Remove(unit);
        }
    }

    private static string? Text(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string Line(int index, string field) => "lines." + index.ToString(CultureInfo.InvariantCulture) + "." + field;

    private static void CheckTracking(AsnLineInput line, StockItem? item, DateOnly today, int index)
    {
        var requirements = TrackingRequirements.Of(item);
        var rotated = !string.Equals(item?.ShelfLifeTrackingMode ?? StockItem.TrackingNone, StockItem.TrackingNone, StringComparison.Ordinal);
        if (requirements.LotRequired && Text(line.SupplierLotNumber) is null)
        {
            throw SupplierPortalErrors.Invalid("asn_lot_required", Line(index, "supplier_lot_number"), "The article is tracked by lot: give the lot number.");
        }

        var tracked = requirements.LotRequired || requirements.SerialRequired;
        var perishable = requirements.ExpiryRequired || rotated;
        if (tracked && perishable && line.LotExpiryDate is null)
        {
            throw SupplierPortalErrors.Invalid("asn_expiry_required", Line(index, "lot_expiry_date"), "The article has a shelf life: give the expiry date.");
        }

        if (line.LotExpiryDate < line.ProductionDate)
        {
            throw SupplierPortalErrors.Invalid("asn_expiry_before_production", Line(index, "lot_expiry_date"), "The expiry date precedes the production date.");
        }

        if (line.LotExpiryDate < today)
        {
            throw SupplierPortalErrors.Invalid("asn_expiry_in_past", Line(index, "lot_expiry_date"), "The expiry date is in the past.");
        }
    }

    private async Task<IReadOnlyDictionary<Guid, PurchaseOrderLine>> CheckCoreAsync(PurchaseOrder order, Guid asnId, IReadOnlyList<AsnLineInput> lines, CancellationToken cancellationToken)
    {
        if (lines.Count == 0)
        {
            throw SupplierPortalErrors.Invalid("asn_no_lines", nameof(lines), "The notice needs at least one line.");
        }

        var orderLines = await orders.LinesOfAsync(order.Id, cancellationToken).ConfigureAwait(false);
        var byId = orderLines.ToDictionary(l => l.Id);
        var capacity = await quantities.ForLinesAsync(order.SupplierId, orderLines, asnId, cancellationToken).ConfigureAwait(false);
        var items = await itemIndex.ForLinesAsync([.. orderLines], cancellationToken).ConfigureAwait(false);
        var today = DateOnly.FromDateTime(context.Now);
        var shipped = new Dictionary<Guid, decimal>();
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            if (line.PurchaseOrderLineId is not { } lineId || !byId.ContainsKey(lineId))
            {
                throw SupplierPortalErrors.Invalid("asn_line_not_in_order", Line(index, "purchase_order_line_id"), "The line does not belong to the order.");
            }

            var quantity = ProcurementDecimal.Round(line.QuantityShipped ?? 0m, 4);
            if (quantity <= 0m)
            {
                throw SupplierPortalErrors.Invalid("asn_invalid_quantity", Line(index, "quantity_shipped"), "The quantity must be positive.");
            }

            CheckTracking(line, items.GetValueOrDefault(lineId), today, index);
            shipped[lineId] = shipped.GetValueOrDefault(lineId) + quantity;
            if (shipped[lineId] > capacity[lineId].MaxShippable)
            {
                throw SupplierPortalErrors.Invalid("asn_quantity_exceeds_open", Line(index, "quantity_shipped"), "The quantity exceeds what is still open on the order line.");
            }
        }

        return byId;
    }

    private async Task WriteCoreAsync(SupplierAsn asn, PurchaseOrder order, AsnInput input, CancellationToken cancellationToken)
    {
        var note = Text(input.SupplierDdtNumber) ?? string.Empty;
        var asnId = asn.Id;
        var supplierId = asn.SupplierId;
        if (await store.Asns.AnyAsync(a => a.SupplierId == supplierId && a.SupplierDdtNumber == note && a.Status != SupplierAsnStatuses.Cancelled && a.Id != asnId, cancellationToken).ConfigureAwait(false))
        {
            throw SupplierPortalErrors.Invalid("asn_ddt_duplicate", "supplier_ddt_number", "Another notice already uses this delivery note number.");
        }

        var inputs = input.Lines ?? [];
        var orderLines = await CheckCoreAsync(order, asnId, inputs, cancellationToken).ConfigureAwait(false);

        // The old content goes first: the codes of the released units must be free before they are written again.
        await ReleaseUnitsAsync(asnId, cancellationToken).ConfigureAwait(false);
        foreach (var old in await store.Lines.ListAsync(l => l.AsnId == asnId, cancellationToken).ConfigureAwait(false))
        {
            store.Lines.Remove(old);
        }

        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var written = await WriteLinesAsync(asn, orderLines, inputs, cancellationToken).ConfigureAwait(false);
        await WriteUnitsAsync(asn, written, input.LogisticUnits ?? [], cancellationToken).ConfigureAwait(false);

        asn.SupplierDdtNumber = note;
        asn.SupplierDdtDate = input.SupplierDdtDate;
        asn.ShipDate = input.ShipDate!.Value;
        asn.ExpectedArrivalDate = input.ExpectedArrivalDate;
        asn.CarrierName = Text(input.CarrierName);
        asn.TrackingNumber = Text(input.TrackingNumber);
        asn.PackagesCount = input.PackagesCount;
        asn.GrossWeightKg = input.GrossWeightKg is { } weight ? ProcurementDecimal.Round(weight, 3) : null;
        asn.Notes = Text(input.Notes);
    }

    private async Task<List<SupplierAsnLine>> WriteLinesAsync(SupplierAsn asn, IReadOnlyDictionary<Guid, PurchaseOrderLine> orderLines, IReadOnlyList<AsnLineInput> inputs, CancellationToken cancellationToken)
    {
        var items = await itemIndex.ForLinesAsync([.. orderLines.Values], cancellationToken).ConfigureAwait(false);
        var written = new List<SupplierAsnLine>(inputs.Count);
        foreach (var input in inputs)
        {
            var orderLine = orderLines[input.PurchaseOrderLineId!.Value];
            var item = items.GetValueOrDefault(orderLine.Id);
            var line = new SupplierAsnLine
            {
                AsnId = asn.Id,
                LineNumber = written.Count + 1,
                PurchaseOrderLineId = orderLine.Id,
                StockItemId = item?.Id,
                ItemSku = item?.Sku,
                Description = orderLine.Description,
                Uom = orderLine.Uom,
                QuantityShipped = ProcurementDecimal.Round(input.QuantityShipped!.Value, 4),
                SupplierLotNumber = Text(input.SupplierLotNumber),
                ProductionDate = input.ProductionDate,
                LotExpiryDate = input.LotExpiryDate,
                Notes = Text(input.Notes),
            };
            line.AssignTenant(asn.TenantId);
            await store.Lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            written.Add(line);
        }

        return written;
    }

    private async Task WriteUnitsAsync(SupplierAsn asn, List<SupplierAsnLine> lines, IReadOnlyList<AsnUnitInput> units, CancellationToken cancellationToken)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var packed = new Dictionary<int, decimal>();
        foreach (var input in units)
        {
            var code = SupplierSscc.Normalize(input.Sscc);
            if (!SupplierSscc.IsValid(code))
            {
                throw SupplierPortalErrors.Invalid("asn_sscc_invalid", "logistic_units", "The SSCC must be 18 digits with a valid GS1 check digit.");
            }

            if (!seen.Add(code) || await store.Units.AnyAsync(u => u.Sscc == code, cancellationToken).ConfigureAwait(false))
            {
                throw SupplierPortalErrors.Invalid("asn_sscc_duplicate", "logistic_units", "The SSCC " + code + " is already in use.");
            }

            var unit = new SupplierAsnUnit
            {
                AsnId = asn.Id,
                Sscc = code,
                UnitType = input.UnitType ?? "pallet",
                GrossWeightKg = input.GrossWeightKg is { } weight ? ProcurementDecimal.Round(weight, 3) : null,
            };
            unit.AssignTenant(asn.TenantId);
            await store.Units.AddAsync(unit, cancellationToken).ConfigureAwait(false);

            foreach (var link in input.Lines ?? [])
            {
                var number = link.LineNumber ?? 0;
                if (number < 1 || number > lines.Count)
                {
                    throw SupplierPortalErrors.Invalid("asn_unit_line_unknown", "logistic_units", "A logistic unit refers to a line the notice does not have.");
                }

                var quantity = ProcurementDecimal.Round(link.Quantity ?? 0m, 4);
                if (quantity <= 0m)
                {
                    throw SupplierPortalErrors.Invalid("asn_invalid_quantity", "logistic_units", "The quantity must be positive.");
                }

                var row = new SupplierAsnUnitLine { AsnId = asn.Id, LogisticUnitId = unit.Id, AsnLineId = lines[number - 1].Id, Quantity = quantity };
                row.AssignTenant(asn.TenantId);
                await store.UnitLines.AddAsync(row, cancellationToken).ConfigureAwait(false);
                packed[number] = packed.GetValueOrDefault(number) + quantity;
            }
        }

        if (packed.Any(p => p.Value > lines[p.Key - 1].QuantityShipped))
        {
            throw SupplierPortalErrors.Invalid("asn_unit_quantity_exceeds_line", "logistic_units", "More is packed than the line ships.");
        }
    }
}
