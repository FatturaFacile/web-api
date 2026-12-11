// <copyright file="LotRecallReportBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Lots;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Builds the recall dossier of a lot (the legacy "LotRecallService@report"), optionally putting the lot, and the lots made
/// from it, in quarantine at the same time. The deliveries to customers are left out because delivery note lines carry no batch
/// number yet.
/// </summary>
/// <param name="movements">The stock movements.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="references">The item and supplier reader.</param>
/// <param name="stockReader">The reader of where the stock is.</param>
/// <param name="traceability">The traceability builder.</param>
/// <param name="restrictions">The lot restrictions.</param>
/// <param name="clock">The clock.</param>
public sealed class LotRecallReportBuilder(
    IRepository<StockMovement> movements,
    IRepository<StockSerialNumber> serials,
    LotReferenceReader references,
    LotRecallStockReader stockReader,
    LotTraceabilityBuilder traceability,
    StockLotRestrictions restrictions,
    IDateTimeProvider clock)
{
    private readonly IRepository<StockMovement> _movements = movements;
    private readonly IRepository<StockSerialNumber> _serials = serials;
    private readonly LotReferenceReader _references = references;
    private readonly LotRecallStockReader _stockReader = stockReader;
    private readonly LotTraceabilityBuilder _traceability = traceability;
    private readonly StockLotRestrictions _restrictions = restrictions;
    private readonly IDateTimeProvider _clock = clock;

    /// <summary>
    /// Builds the dossier of a lot.
    /// </summary>
    /// <param name="lot">The lot.</param>
    /// <param name="options">What the recall does besides reporting.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dossier.</returns>
    public Task<LotRecallReportDto> BuildAsync(StockLot lot, LotRecallOptions options, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lot);
        ArgumentNullException.ThrowIfNull(options);
        return BuildCoreAsync(lot, options, cancellationToken);
    }

    private static decimal Quantity(decimal value) => InventoryMath.Quantity(value);

    private static string? NameOf(Contact? supplier) =>
        supplier is null || string.IsNullOrWhiteSpace(supplier.DisplayName) ? null : supplier.DisplayName;

    private static string StatusOf(StockSerialNumber serial) =>
        string.IsNullOrEmpty(serial.ComplianceStatus) ? StockLot.ComplianceReleased : serial.ComplianceStatus;

    private static LotRecallIssueDto ToIssue(StockMovement movement) =>
        new(movement.Id, movement.MovementType, Math.Abs(movement.Quantity), movement.OriginDocumentType ?? movement.ReferenceType, movement.OriginDocumentId ?? movement.ReferenceId, movement.ExecutedAt);

    private async Task<(StockLot Subject, List<StockLot> Affected)> ResolveAsync(StockLot lot, LotRecallOptions options, CancellationToken cancellationToken)
    {
        var downstream = await _traceability.DownstreamLotsAsync(lot, cancellationToken).ConfigureAwait(false);
        var subject = lot;
        if (options.Quarantine)
        {
            var changed = (await _restrictions.RestrictAsync(lot, options.Status, options.Reason, options.Cascade, cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
            downstream = [.. downstream.Select(l => changed.GetValueOrDefault(l.Id) ?? l)];
            subject = changed.GetValueOrDefault(lot.Id) ?? lot;
        }

        return (subject, downstream.OrderBy(l => l.LotNumber, StringComparer.Ordinal).ToList());
    }

    private async Task<LotsPart> BuildLotsAsync(List<StockLot> affected, IReadOnlyList<LotRecallStockEntry> stockEntries, IReadOnlyList<StockMovement> issueRows, DateOnly today, CancellationToken cancellationToken)
    {
        var lotDtos = new List<LotRecallLotDto>(affected.Count);
        var breakdown = new List<LotRecallBreakdownRowDto>();
        var available = 0m;
        var restrictedQuantity = 0m;
        foreach (var affectedLot in affected)
        {
            var item = await _references.ItemAsync(affectedLot.StockItemId, cancellationToken).ConfigureAwait(false);
            var effective = affectedLot.EffectiveComplianceStatus(today);
            var isRestricted = affectedLot.IsQuarantined || StockLot.RestrictedStatuses.Contains(effective, StringComparer.Ordinal);
            var stock = stockEntries.Where(e => e.LotId == affectedLot.Id).Select(e => e.Row).ToList();
            breakdown.AddRange(stock.Select(row => new LotRecallBreakdownRowDto(affectedLot.Id, affectedLot.LotNumber, item?.Sku, item?.Name, effective, row)));
            available += stock.Sum(row => row.Available);
            restrictedQuantity += isRestricted ? stock.Sum(row => row.OnHand) : 0m;
            var issues = issueRows.Where(m => m.LotId == affectedLot.Id).OrderBy(m => m.ExecutedAt).ThenBy(m => m.Id).Select(ToIssue).ToList();
            lotDtos.Add(new LotRecallLotDto(affectedLot.Id, affectedLot.LotNumber, affectedLot.StockItemId, item?.Sku, item?.Name, affectedLot.ExpirationDate, affectedLot.IsQuarantined, effective, affectedLot.BlockReason, stock.Sum(r => r.OnHand), stock, [], issues));
        }

        return new LotsPart(lotDtos, breakdown, available, restrictedQuantity);
    }

    private async Task<List<LotRecallSerialDto>> BuildSerialsAsync(Guid[] lotIds, CancellationToken cancellationToken)
    {
        var serialRows = (await _serials.ListAsync(s => s.LotId != null && lotIds.Contains(s.LotId.Value), cancellationToken).ConfigureAwait(false))
            .OrderBy(s => s.SerialNumber, StringComparer.Ordinal)
            .ToList();
        var binIds = serialRows.Where(s => s.CurrentWarehouseBinId.HasValue).Select(s => s.CurrentWarehouseBinId!.Value).Distinct().ToArray();
        var warehouses = await _stockReader.WarehouseNamesAsync(binIds, cancellationToken).ConfigureAwait(false);
        var result = new List<LotRecallSerialDto>(serialRows.Count);
        foreach (var serial in serialRows)
        {
            var item = await _references.ItemAsync(serial.StockItemId, cancellationToken).ConfigureAwait(false);
            var warehouseName = serial.CurrentWarehouseBinId is { } bin ? warehouses.GetValueOrDefault(bin) : null;
            result.Add(new LotRecallSerialDto(serial.Id, serial.SerialNumber, item?.Sku, item?.Name, serial.Status, StatusOf(serial), warehouseName, serial.WarrantyStartDate, serial.WarrantyEndDate));
        }

        return result;
    }

    private async Task<LotRecallReportDto> BuildCoreAsync(StockLot lot, LotRecallOptions options, CancellationToken cancellationToken)
    {
        var (subject, affected) = await ResolveAsync(lot, options, cancellationToken).ConfigureAwait(false);
        var ids = affected.Select(l => l.Id).ToArray();
        var today = DateOnly.FromDateTime(_clock.UtcNow);
        var stockEntries = await _stockReader.StockOfLotsAsync(ids, cancellationToken).ConfigureAwait(false);
        var issueRows = await _movements.ListAsync(m => m.LotId != null && ids.Contains(m.LotId.Value) && m.SourceLocationId != null && m.DestinationLocationId == null, cancellationToken).ConfigureAwait(false);
        var (consumed, produced) = await _traceability.ConsumptionAsync(ids, cancellationToken).ConfigureAwait(false);
        var part = await BuildLotsAsync(affected, stockEntries, issueRows, today, cancellationToken).ConfigureAwait(false);
        var serialDtos = await BuildSerialsAsync(ids, cancellationToken).ConfigureAwait(false);
        var subjectItem = await _references.ItemAsync(subject.StockItemId, cancellationToken).ConfigureAwait(false);
        var supplier = subject.SupplierId is { } supplierId ? await _references.SupplierAsync(supplierId, cancellationToken).ConfigureAwait(false) : null;
        var onHandTotal = part.Lots.Sum(l => l.OnHand);
        var received = onHandTotal > 0m || consumed > 0m ? onHandTotal + consumed : 0m;
        var kpis = new LotRecallKpisDto(
            Quantity(received),
            Quantity(produced),
            Quantity(consumed),
            TotalShipped: 0m,
            Quantity(onHandTotal),
            Quantity(part.Available),
            Quantity(part.Restricted),
            part.Lots.Count,
            serialDtos.Count,
            AffectedCustomersCount: 0,
            AffectedDdtsCount: 0,
            AffectedInvoicesCount: 0);
        return new LotRecallReportDto(
            subject.Id,
            subject.LotNumber,
            subjectItem?.Sku,
            subjectItem?.Name,
            NameOf(supplier),
            subject.CoaReference,
            options.Quarantine || subject.IsQuarantined,
            subject.EffectiveComplianceStatus(today),
            subject.BlockReason,
            subject.BlockedAt,
            _clock.UtcNow,
            part.Lots,
            [],
            new LotRecallTotalsDto(part.Lots.Count, Quantity(onHandTotal), Delivered: 0m),
            kpis,
            part.Breakdown,
            [],
            serialDtos);
    }

    private sealed record LotsPart(IReadOnlyList<LotRecallLotDto> Lots, IReadOnlyList<LotRecallBreakdownRowDto> Breakdown, decimal Available, decimal Restricted);
}
