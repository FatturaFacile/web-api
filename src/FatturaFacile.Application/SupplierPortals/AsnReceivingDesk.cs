// <copyright file="AsnReceivingDesk.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// The bridge between the shipping notices and the goods receiving: look a notice up, prefill the receipt, and move the
/// notice forward as the goods arrive.
/// </summary>
/// <param name="store">The notices.</param>
/// <param name="orders">The order repositories.</param>
/// <param name="reader">Reads the notices.</param>
/// <param name="context">The clock.</param>
public sealed class AsnReceivingDesk(AsnStore store, OrderCollaborationStore orders, AsnReader reader, SupplierPortalContext context)
{
    /// <summary>Reads a notice the company can see; drafts belong to the supplier alone.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record of the notice.</returns>
    /// <exception cref="EntityNotFoundException">The company has no such notice.</exception>
    public async Task<SupplierAsn> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var asn = await store.Asns.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return asn is not null && !string.Equals(asn.Status, SupplierAsnStatuses.Draft, StringComparison.Ordinal)
            ? asn
            : throw SupplierPortalErrors.Missing("asn");
    }

    /// <summary>
    /// Finds the notice a code points to: an SSCC, a notice number or a delivery note number. When several suppliers used
    /// the same delivery note number, the notice still receivable and then the latest wins.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notice.</returns>
    public Task<SupplierAsn> LookupAsync(string? code, CancellationToken cancellationToken) => LookupCoreAsync((code ?? string.Empty).Trim(), cancellationToken);

    /// <summary>Builds the receiving data of a notice, or of one of its logistic units.</summary>
    /// <param name="asn">The notice.</param>
    /// <param name="sscc">The only unit wanted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receiving data.</returns>
    public Task<ReceivingInfoDto> PrefillAsync(SupplierAsn asn, string? sscc, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(asn);
        return PrefillCoreAsync(asn, string.IsNullOrWhiteSpace(sscc) ? null : SupplierSscc.Normalize(sscc), cancellationToken);
    }

    /// <summary>
    /// Allocates received quantities to the lines of a notice (the line of the same lot first, then in line order) and
    /// moves the notice to receiving or received. Nothing is saved.
    /// </summary>
    /// <param name="asnId">The notice, which must be on its way.</param>
    /// <param name="received">The received lines.</param>
    /// <param name="receiptId">The goods receipt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="false"/> when nothing of the receipt belongs to the notice.</returns>
    public Task<bool> ApplyAsync(Guid asnId, IReadOnlyList<PurchaseReceiptLine> received, Guid receiptId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(received);
        return ApplyCoreAsync(asnId, received, receiptId, cancellationToken);
    }

    private static bool IsReceivable(SupplierAsn asn) => SupplierAsnStatuses.InTransit.Contains(asn.Status, StringComparer.Ordinal);

    private async Task<SupplierAsn> LookupCoreAsync(string code, CancellationToken cancellationToken)
    {
        if (code.Length == 0)
        {
            throw SupplierPortalErrors.Missing("asn");
        }

        var sscc = SupplierSscc.Normalize(code);
        if (SupplierSscc.IsValid(sscc))
        {
            var units = await store.Units.ListAsync(u => u.Sscc == sscc, cancellationToken).ConfigureAwait(false);
            if (units.Count > 0)
            {
                return await RequireAsync(units[0].AsnId, cancellationToken).ConfigureAwait(false);
            }
        }

        var matches = await store.Asns.ListAsync(a => a.Status != SupplierAsnStatuses.Draft && (a.AsnNumber == code || a.SupplierDdtNumber == code), cancellationToken).ConfigureAwait(false);
        return matches
            .OrderByDescending(a => string.Equals(a.AsnNumber, code, StringComparison.Ordinal))
            .ThenByDescending(IsReceivable)
            .ThenByDescending(a => a.SubmittedAt)
            .FirstOrDefault() ?? throw SupplierPortalErrors.Missing("asn");
    }

    private async Task<ReceivingInfoDto> PrefillCoreAsync(SupplierAsn asn, string? code, CancellationToken cancellationToken)
    {
        var lines = await reader.LinesAsync(asn.Id, cancellationToken).ConfigureAwait(false);
        var units = await reader.UnitsAsync(asn.Id, lines, cancellationToken).ConfigureAwait(false);
        var unit = code is null
            ? null
            : units.FirstOrDefault(u => string.Equals(u.Sscc, code, StringComparison.Ordinal)) ?? throw SupplierPortalErrors.Missing("asn_sscc");
        var packed = unit?.Lines.GroupBy(l => l.AsnLineId).ToDictionary(g => g.Key, g => g.Sum(l => decimal.Parse(l.Quantity, CultureInfo.InvariantCulture)));
        var expected = lines
            .Select(l => (Line: l, Quantity: packed is null ? Math.Max(0m, l.QuantityShipped - l.QuantityReceived) : packed.GetValueOrDefault(l.Id)))
            .Where(l => l.Quantity > 0m)
            .ToList();
        var order = await orders.RequireOrderAsync(asn.PurchaseOrderId, cancellationToken).ConfigureAwait(false);
        return new ReceivingInfoDto(
            new ReceivingNoticeDto(asn.Id, asn.AsnNumber, asn.Status, asn.SupplierDdtNumber, asn.SupplierDdtDate, asn.ExpectedArrivalDate, asn.CarrierName, asn.TrackingNumber),
            new ReceivingOrderDto(order.Id, order.OrderNumber, order.Status),
            asn.SupplierId,
            IsReceivable(asn),
            unit is null ? null : new ReceivingUnitRefDto(unit.Sscc, unit.UnitType),
            units,
            [
                .. expected.Select(e => new ReceivingLineDto(
                    e.Line.Id,
                    e.Line.LineNumber,
                    e.Line.PurchaseOrderLineId,
                    e.Line.StockItemId,
                    e.Line.ItemSku,
                    e.Line.Description,
                    e.Line.Uom,
                    ProcurementDecimal.Text(e.Line.QuantityShipped, 4),
                    ProcurementDecimal.Text(e.Line.QuantityReceived, 4),
                    ProcurementDecimal.Text(e.Quantity, 4),
                    e.Line.SupplierLotNumber,
                    e.Line.ProductionDate,
                    e.Line.LotExpiryDate)),
            ],
            new ReceivingReceiptDto(
                order.Id,
                asn.SupplierDdtNumber,
                [.. expected.Select(e => new ReceivingReceiptLineDto(e.Line.PurchaseOrderLineId, ProcurementDecimal.Text(e.Quantity, 4), e.Line.SupplierLotNumber, e.Line.LotExpiryDate))]));
    }

    private async Task<bool> ApplyCoreAsync(Guid asnId, IReadOnlyList<PurchaseReceiptLine> received, Guid receiptId, CancellationToken cancellationToken)
    {
        var asn = await store.Asns.GetByIdAsync(asnId, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("asn");
        if (!IsReceivable(asn))
        {
            throw SupplierPortalErrors.Invalid("asn_not_receivable", "status", "The current status of this shipment does not allow receiving it.");
        }

        var lines = new List<SupplierAsnLine>();
        foreach (var read in await reader.LinesAsync(asnId, cancellationToken).ConfigureAwait(false))
        {
            lines.Add(await store.Lines.GetByIdAsync(read.Id, cancellationToken).ConfigureAwait(false) ?? read);
        }

        var applied = false;
        foreach (var entry in received)
        {
            var remaining = entry.QuantityReceived;
            var candidates = lines
                .Where(l => l.PurchaseOrderLineId == entry.PurchaseOrderLineId)
                .OrderByDescending(l => !string.IsNullOrWhiteSpace(entry.LotNumber) && string.Equals(l.SupplierLotNumber, entry.LotNumber.Trim(), StringComparison.OrdinalIgnoreCase))
                .ThenBy(l => l.LineNumber);
            foreach (var line in candidates)
            {
                var take = Math.Min(line.QuantityShipped - line.QuantityReceived, remaining);
                if (take <= 0m)
                {
                    continue;
                }

                line.QuantityReceived += take;
                store.Lines.Update(line);
                remaining -= take;
                applied = true;
            }
        }

        if (!applied)
        {
            return false;
        }

        var complete = lines.TrueForAll(l => l.QuantityReceived >= l.QuantityShipped);
        asn.Status = complete ? SupplierAsnStatuses.Received : SupplierAsnStatuses.Receiving;
        asn.ReceivingStartedAt ??= context.Now;
        asn.ReceivedAt = complete ? context.Now : null;
        asn.LastPurchaseReceiptId = receiptId;
        store.Asns.Update(asn);
        return true;
    }
}
