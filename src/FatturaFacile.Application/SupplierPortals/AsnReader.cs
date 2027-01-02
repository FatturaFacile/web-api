// <copyright file="AsnReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Reads shipping notices as the screens show them.
/// </summary>
/// <param name="store">The notices.</param>
/// <param name="orders">The order repositories.</param>
public sealed class AsnReader(AsnStore store, OrderCollaborationStore orders)
{
    /// <summary>Reads one notice with its lines and logistic units.</summary>
    /// <param name="asn">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notice with its content.</returns>
    public Task<AsnDto> ReadOneAsync(SupplierAsn asn, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(asn);
        return ReadContentAsync(asn, cancellationToken);
    }

    /// <summary>Reads the headers of a page of notices.</summary>
    /// <param name="asns">The notices.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notices without lines and units.</returns>
    public Task<IReadOnlyList<AsnDto>> ReadHeadersAsync(IReadOnlyList<SupplierAsn> asns, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(asns);
        return LoadAsync(asns, content: false, cancellationToken);
    }

    /// <summary>Reads the logistic units of a notice with their packed quantities.</summary>
    /// <param name="asnId">The notice.</param>
    /// <param name="lines">The notice lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The units by code.</returns>
    public async Task<IReadOnlyList<AsnUnitDto>> UnitsAsync(Guid asnId, IReadOnlyList<SupplierAsnLine> lines, CancellationToken cancellationToken)
    {
        var numbers = lines.ToDictionary(l => l.Id, l => l.LineNumber);
        var units = await store.Units.ListAsync(u => u.AsnId == asnId, cancellationToken).ConfigureAwait(false);
        var packed = await store.UnitLines.ListAsync(l => l.AsnId == asnId, cancellationToken).ConfigureAwait(false);
        return
        [
            .. units.OrderBy(u => u.Sscc, StringComparer.Ordinal).Select(u => new AsnUnitDto(
                u.Id,
                u.Sscc,
                u.UnitType,
                ProcurementDecimal.Text(u.GrossWeightKg, 3),
                [
                    .. packed.Where(p => p.LogisticUnitId == u.Id).Select(p => new AsnUnitLineDto(
                        p.AsnLineId,
                        numbers.TryGetValue(p.AsnLineId, out var number) ? number : null,
                        ProcurementDecimal.Text(p.Quantity, 4))),
                ])),
        ];
    }

    /// <summary>Reads the lines of a notice in their order.</summary>
    /// <param name="asnId">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<SupplierAsnLine>> LinesAsync(Guid asnId, CancellationToken cancellationToken) =>
        [.. (await store.Lines.ListAsync(l => l.AsnId == asnId, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.LineNumber)];

    private static AsnLineDto ToLine(SupplierAsnLine l) => new(
        l.Id,
        l.LineNumber,
        l.PurchaseOrderLineId,
        l.ItemSku,
        l.Description,
        l.Uom,
        ProcurementDecimal.Text(l.QuantityShipped, 4),
        ProcurementDecimal.Text(l.QuantityReceived, 4),
        l.SupplierLotNumber,
        l.ProductionDate,
        l.LotExpiryDate,
        l.Notes);

    private async Task<AsnDto> ReadContentAsync(SupplierAsn asn, CancellationToken cancellationToken) =>
        (await LoadAsync([asn], content: true, cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<AsnDto>> LoadAsync(IReadOnlyList<SupplierAsn> asns, bool content, CancellationToken cancellationToken)
    {
        var orderIds = asns.Select(a => a.PurchaseOrderId).Distinct().ToList();
        var supplierIds = asns.Select(a => a.SupplierId).Distinct().ToList();
        var numbers = (await orders.Orders.ListAsync(o => orderIds.Contains(o.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id, o => o.OrderNumber);
        var names = (await orders.Suppliers.ListAsync(s => supplierIds.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id, s => s.CompanyName);
        var result = new List<AsnDto>(asns.Count);
        foreach (var asn in asns)
        {
            var lines = content ? await LinesAsync(asn.Id, cancellationToken).ConfigureAwait(false) : [];
            var units = content ? await UnitsAsync(asn.Id, lines, cancellationToken).ConfigureAwait(false) : [];
            var draft = string.Equals(asn.Status, SupplierAsnStatuses.Draft, StringComparison.Ordinal);
            result.Add(new AsnDto(
                asn.Id,
                asn.AsnNumber,
                asn.Status,
                asn.PurchaseOrderId,
                numbers.TryGetValue(asn.PurchaseOrderId, out var number) ? new AsnOrderRefDto(asn.PurchaseOrderId, number) : null,
                asn.SupplierId,
                names.GetValueOrDefault(asn.SupplierId),
                asn.SupplierDdtNumber,
                asn.SupplierDdtDate,
                asn.ShipDate,
                asn.ExpectedArrivalDate,
                asn.CarrierName,
                asn.TrackingNumber,
                asn.PackagesCount,
                ProcurementDecimal.Text(asn.GrossWeightKg, 3),
                asn.Notes,
                asn.SubmittedAt,
                asn.ReceivingStartedAt,
                asn.ReceivedAt,
                asn.CancelledAt,
                asn.CancelReason,
                asn.LastPurchaseReceiptId,
                draft,
                draft,
                draft || string.Equals(asn.Status, SupplierAsnStatuses.Submitted, StringComparison.Ordinal),
                asn.CreatedAt,
                [.. lines.Select(ToLine)],
                units));
        }

        return result;
    }
}
