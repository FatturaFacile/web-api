// <copyright file="LotTraceabilityBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Builds the traceability tree of a lot (the legacy "LotTraceabilityService" backward and forward trees): back from a finished
/// lot to the lots it was made from, or forward from a raw lot to the lots made from it. The deliveries that shipped a lot are
/// not listed because the delivery note lines carry no batch number yet.
/// </summary>
/// <param name="lots">The stock lots.</param>
/// <param name="links">The genealogy links.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="references">The item and supplier reader.</param>
/// <param name="clock">The clock.</param>
public sealed class LotTraceabilityBuilder(
    IRepository<StockLot> lots,
    IRepository<StockLotLink> links,
    IRepository<StockSerialNumber> serials,
    LotReferenceReader references,
    IDateTimeProvider clock)
{
    /// <summary>
    /// The depth beyond which a chain is not walked: real genealogies are a few levels deep.
    /// </summary>
    public const int MaxDepth = 25;

    private readonly IRepository<StockLot> _lots = lots;
    private readonly IRepository<StockLotLink> _links = links;
    private readonly IRepository<StockSerialNumber> _serials = serials;
    private readonly LotReferenceReader _references = references;
    private readonly IDateTimeProvider _clock = clock;

    /// <summary>
    /// Builds the tree of the lots the given lot comes from.
    /// </summary>
    /// <param name="lot">The lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tree.</returns>
    public Task<LotTraceNodeDto> BackwardAsync(StockLot lot, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lot);
        return NodeAsync(lot, via: null, backward: true, [lot.Id], 0, cancellationToken);
    }

    /// <summary>
    /// Builds the tree of the lots made from the given lot.
    /// </summary>
    /// <param name="lot">The lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tree.</returns>
    public Task<LotTraceNodeDto> ForwardAsync(StockLot lot, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lot);
        return NodeAsync(lot, via: null, backward: false, [lot.Id], 0, cancellationToken);
    }

    /// <summary>
    /// Lists the lot and every lot made from it, directly or not.
    /// </summary>
    /// <param name="lot">The lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lots, the given lot first and the others by identifier.</returns>
    public Task<IReadOnlyList<StockLot>> DownstreamLotsAsync(StockLot lot, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lot);
        return DownstreamCoreAsync(lot, cancellationToken);
    }

    /// <summary>
    /// Adds up what the given lots consumed as components of other lots and what was consumed to make them.
    /// </summary>
    /// <param name="lotIds">The lots.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quantity the lots gave up as components, and the quantity that was consumed to produce them.</returns>
    public Task<(decimal Consumed, decimal Produced)> ConsumptionAsync(IReadOnlyCollection<Guid> lotIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lotIds);
        return ConsumptionCoreAsync([.. lotIds], cancellationToken);
    }

    private static DateOnly? DayOf(DateTime? value) => value is { } moment ? DateOnly.FromDateTime(moment) : null;

    private static string SupplierNameOf(Contact? supplier) =>
        supplier is null || string.IsNullOrWhiteSpace(supplier.DisplayName) ? string.Empty : supplier.DisplayName;

    private static LotTraceSerialDto ToSerialDto(StockSerialNumber serial) =>
        new(serial.Id, serial.SerialNumber, serial.Status, string.IsNullOrEmpty(serial.ComplianceStatus) ? StockLot.ComplianceReleased : serial.ComplianceStatus);

    private async Task<(decimal Consumed, decimal Produced)> ConsumptionCoreAsync(Guid[] ids, CancellationToken cancellationToken)
    {
        var rows = await _links.ListAsync(l => ids.Contains(l.LotId) || ids.Contains(l.ComponentLotId), cancellationToken).ConfigureAwait(false);
        var consumed = rows.Where(l => ids.Contains(l.ComponentLotId)).Sum(l => l.QuantityConsumed ?? 0m);
        var produced = rows.Where(l => ids.Contains(l.LotId)).Sum(l => l.QuantityConsumed ?? 0m);
        return (consumed, produced);
    }

    private async Task<IReadOnlyList<StockLot>> DownstreamCoreAsync(StockLot lot, CancellationToken cancellationToken)
    {
        var seen = new HashSet<Guid> { lot.Id };
        var frontier = new List<Guid> { lot.Id };
        for (var depth = 0; frontier.Count > 0 && depth < MaxDepth; depth++)
        {
            var current = frontier.ToArray();
            var derived = await _links.ListAsync(l => current.Contains(l.ComponentLotId), cancellationToken).ConfigureAwait(false);
            frontier = [.. derived.Select(l => l.LotId).Where(seen.Add)];
        }

        var found = await _lots.ListAsync(l => seen.Contains(l.Id), cancellationToken).ConfigureAwait(false);
        return [lot, .. found.Where(l => l.Id != lot.Id).OrderBy(l => l.Id)];
    }

    private async Task<List<LotTraceNodeDto>> ChildrenAsync(StockLot lot, bool backward, HashSet<Guid> path, int depth, CancellationToken cancellationToken)
    {
        var children = new List<LotTraceNodeDto>();
        if (depth >= MaxDepth)
        {
            return children;
        }

        var lotId = lot.Id;
        var linkRows = backward
            ? await _links.ListAsync(l => l.LotId == lotId, cancellationToken).ConfigureAwait(false)
            : await _links.ListAsync(l => l.ComponentLotId == lotId, cancellationToken).ConfigureAwait(false);
        foreach (var link in linkRows.OrderBy(l => l.Id))
        {
            var nextId = backward ? link.ComponentLotId : link.LotId;
            var next = path.Contains(nextId) ? null : await _lots.GetByIdAsync(nextId, cancellationToken).ConfigureAwait(false);
            if (next is not null)
            {
                children.Add(await NodeAsync(next, link, backward, [.. path, next.Id], depth + 1, cancellationToken).ConfigureAwait(false));
            }
        }

        return children;
    }

    private async Task<LotTraceNodeDto> NodeAsync(StockLot lot, StockLotLink? via, bool backward, HashSet<Guid> path, int depth, CancellationToken cancellationToken)
    {
        var item = await _references.ItemAsync(lot.StockItemId, cancellationToken).ConfigureAwait(false);
        var supplier = lot.SupplierId is { } supplierId ? await _references.SupplierAsync(supplierId, cancellationToken).ConfigureAwait(false) : null;
        var supplierName = SupplierNameOf(supplier);
        var serialRows = await _serials.ListAsync(s => s.LotId == lot.Id, cancellationToken).ConfigureAwait(false);
        var children = await ChildrenAsync(lot, backward, path, depth, cancellationToken).ConfigureAwait(false);
        return new LotTraceNodeDto(
            lot.Id,
            lot.LotNumber,
            lot.LotLevel,
            lot.StockItemId,
            item?.Sku,
            item?.Name,
            lot.SupplierId,
            supplierName.Length == 0 ? null : supplierName,
            lot.SupplierLotNumber,
            lot.ManufacturingDate,
            lot.ProductionDate ?? lot.ManufacturingDate,
            lot.ExpirationDate,
            DayOf(lot.ReceivedAt),
            lot.IsQuarantined,
            lot.EffectiveComplianceStatus(DateOnly.FromDateTime(_clock.UtcNow)),
            lot.BlockReason,
            lot.CoaReference,
            HasCoa: false,
            via?.QuantityConsumed,
            via?.ProductionOrderId,
            [.. serialRows.OrderBy(s => s.SerialNumber, StringComparer.Ordinal).Select(ToSerialDto)],
            [],
            children);
    }
}
