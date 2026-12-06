// <copyright file="RfqRequisitionSourcing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The RFQ side of the requisitions (Laravel "Mod044RequisitionAdapter"): finds the requisition lines that can be put out to
/// tender, books and releases the quoted quantity and marks the requisition lines ordered when an RFQ is awarded.
/// </summary>
/// <param name="requisitions">The requisition repository.</param>
/// <param name="requisitionLines">The requisition line repository.</param>
/// <param name="catalogs">The supplier catalogue repository.</param>
/// <param name="rfqs">The RFQ repository.</param>
/// <param name="rfqLines">The RFQ line repository.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RfqRequisitionSourcing(
    IRepository<PurchaseRequisition> requisitions,
    IRepository<PurchaseRequisitionLine> requisitionLines,
    IRepository<SupplierCatalog> catalogs,
    IRepository<Rfq> rfqs,
    IRepository<RfqLine> rfqLines,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    private const string RequisitionsField = "purchase_requisition_ids";
    private const string LineIdsField = "line_ids";
    private const string LinesField = "lines";

    /// <summary>
    /// Sums the quantity of RFQ lines by the requisition line they stand for.
    /// </summary>
    /// <param name="lines">The RFQ lines.</param>
    /// <returns>The quantity by requisition line (only lines that stand for a requisition line).</returns>
    public static IReadOnlyDictionary<Guid, decimal> QuantitiesOf(IEnumerable<RfqLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return lines
            .Where(l => l.PurchaseRequisitionLineId is not null)
            .GroupBy(l => l.PurchaseRequisitionLineId!.Value)
            .ToDictionary(g => g.Key, g => g.Sum(l => l.Quantity));
    }

    /// <summary>
    /// Finds the lines of approved requisitions that still have quantity to quote.
    /// </summary>
    /// <param name="requisitionIds">The requisitions.</param>
    /// <param name="lineIds">The lines to take, or <see langword="null"/> for every open line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quotable lines, requisition by requisition.</returns>
    /// <exception cref="Exceptions.RequestValidationException">A requisition is unknown or not approved, or a line is exhausted or foreign.</exception>
    public Task<IReadOnlyList<QuotableLine>> QuotableLinesAsync(IReadOnlyList<Guid> requisitionIds, IReadOnlyList<Guid>? lineIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requisitionIds);
        return QuotableLinesCoreAsync(requisitionIds, lineIds, cancellationToken);
    }

    /// <summary>
    /// Books quantity on requisition lines for an RFQ: the quoted quantity grows and an approved requisition moves to sourcing.
    /// </summary>
    /// <param name="quantities">The quantity to book, by requisition line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the quantity is booked.</returns>
    /// <exception cref="Exceptions.RequestValidationException">A line does not exist or the quantity exceeds what is left.</exception>
    public Task LockAsync(IReadOnlyDictionary<Guid, decimal> quantities, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quantities);
        return LockCoreAsync(quantities, cancellationToken);
    }

    /// <summary>
    /// Gives back the quantity an RFQ had booked and reopens the requisitions that no RFQ keeps in sourcing.
    /// </summary>
    /// <param name="quantities">The quantity to give back, by requisition line.</param>
    /// <param name="excludingRfqId">The RFQ that releases the quantity (its lines no longer keep a requisition in sourcing).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the quantity is released.</returns>
    public Task ReleaseAsync(IReadOnlyDictionary<Guid, decimal> quantities, Guid? excludingRfqId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quantities);
        return ReleaseCoreAsync(quantities, excludingRfqId, cancellationToken);
    }

    /// <summary>
    /// Marks the requisition lines of an awarded RFQ ordered and the requisitions whose lines are all ordered.
    /// </summary>
    /// <param name="rfq">The awarded RFQ.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the requisitions are updated.</returns>
    public Task MarkOrderedAsync(Rfq rfq, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rfq);
        return MarkOrderedCoreAsync(rfq, cancellationToken);
    }

    /// <summary>
    /// Moves a requisition that sits in sourcing back to approved (an RFQ that quotes the whole requisition was cancelled).
    /// </summary>
    /// <param name="requisitionId">The requisition.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the requisition is reopened.</returns>
    public Task ReopenAsync(Guid requisitionId, CancellationToken cancellationToken) => ReopenCoreAsync(requisitionId, cancellationToken);

    private static decimal Round(decimal value) => decimal.Round(value, 4, MidpointRounding.AwayFromZero);

    private static void EnsureNotRequested(HashSet<Guid>? wanted, PurchaseRequisitionLine line)
    {
        if (wanted is not null)
        {
            throw ProcurementErrors.RuleViolation(LineIdsField, $"Requisition line {line.Description} has no remaining unquoted quantity.");
        }
    }

    private static void EnsureEveryLineFound(HashSet<Guid>? wanted, List<QuotableLine> found)
    {
        if (wanted is null)
        {
            return;
        }

        var foundIds = found.Select(l => l.Id).ToHashSet();
        var missing = wanted.FirstOrDefault(id => !foundIds.Contains(id));
        if (missing != Guid.Empty)
        {
            throw ProcurementErrors.RuleViolation(LineIdsField, $"Requisition line {missing} does not belong to the selected approved requisitions.");
        }
    }

    private async Task<IReadOnlyList<QuotableLine>> QuotableLinesCoreAsync(IReadOnlyList<Guid> requisitionIds, IReadOnlyList<Guid>? lineIds, CancellationToken cancellationToken)
    {
        var ids = requisitionIds.Distinct().ToList();
        var headers = (await requisitions.ListAsync(r => ids.Contains(r.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id);
        foreach (var id in requisitionIds)
        {
            var header = headers.GetValueOrDefault(id)
                ?? throw ProcurementErrors.RuleViolation(RequisitionsField, $"Purchase requisition {id} was not found in this tenant.");
            if (!RequisitionStatuses.IsQuotable(header.Status))
            {
                throw ProcurementErrors.RuleViolation(RequisitionsField, $"Purchase requisition {header.RequisitionNumber} must be approved before creating an RFQ.");
            }
        }

        var rows = await requisitionLines.ListAsync(l => ids.Contains(l.PurchaseRequisitionId), cancellationToken).ConfigureAwait(false);
        var skus = await SkusAsync(rows, cancellationToken).ConfigureAwait(false);
        var wanted = lineIds?.ToHashSet();
        var result = new List<QuotableLine>();
        foreach (var id in ids)
        {
            foreach (var line in rows.Where(l => l.PurchaseRequisitionId == id).OrderBy(l => l.LineNumber))
            {
                if (wanted?.Contains(line.Id) == false)
                {
                    continue;
                }

                var remaining = Round(line.Quantity - Math.Max(Math.Max(line.QuantityQuoted, line.QuantityOrdered), line.ConvertedQuantity));
                if (remaining <= 0m)
                {
                    EnsureNotRequested(wanted, line);
                    continue;
                }

                var header = headers[id];
                var sku = line.SupplierCatalogId is { } catalogId ? skus.GetValueOrDefault(catalogId) : null;
                result.Add(new QuotableLine(line.Id, id, header.RequisitionNumber, header.Currency.ToUpperInvariant(), header.CostCenterId, sku, line.Description, remaining, line.UnitOfMeasure, Round(line.EstimatedUnitPrice), header.RequestedDeliveryDate));
            }
        }

        EnsureEveryLineFound(wanted, result);
        return result;
    }

    private async Task<Dictionary<Guid, string?>> SkusAsync(IReadOnlyList<PurchaseRequisitionLine> rows, CancellationToken cancellationToken)
    {
        var catalogIds = rows.Where(l => l.SupplierCatalogId is not null).Select(l => l.SupplierCatalogId!.Value).Distinct().ToList();
        var entries = await catalogs.ListAsync(c => catalogIds.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        return entries.ToDictionary(c => c.Id, c => c.InternalSku);
    }

    private async Task ReopenCoreAsync(Guid requisitionId, CancellationToken cancellationToken)
    {
        if (await requisitions.GetByIdAsync(requisitionId, cancellationToken).ConfigureAwait(false) is not { } header
            || !StatusMatch.Is(header.Status, RequisitionStatuses.Sourcing))
        {
            return;
        }

        header.SetFlowStatus(RequisitionStatuses.Approved, clock.UtcNow, header.IsLocked);
        requisitions.Update(header);
    }

    private async Task LockCoreAsync(IReadOnlyDictionary<Guid, decimal> quantities, CancellationToken cancellationToken)
    {
        if (quantities.Count == 0)
        {
            return;
        }

        var ids = quantities.Keys.ToList();
        var rows = (await TrackedEntities.LoadAsync(requisitionLines, ids, cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        foreach (var (lineId, quantity) in quantities)
        {
            var line = rows.GetValueOrDefault(lineId) ?? throw ProcurementErrors.RuleViolation(LinesField, $"Source requisition line {lineId} was not found.");
            if (line.QuantityQuoted + Round(quantity) > line.Quantity)
            {
                throw ProcurementErrors.RuleViolation(LinesField, $"Quoted quantity exceeds remaining unquoted quantity for requisition line '{line.Description}'.");
            }

            line.LockForRfq(Round(quantity));
            requisitionLines.Update(line);
        }

        var headerIds = rows.Values.Select(l => l.PurchaseRequisitionId).Distinct().ToList();
        var now = clock.UtcNow;
        foreach (var header in await TrackedEntities.LoadAsync(requisitions, headerIds, cancellationToken).ConfigureAwait(false))
        {
            if (StatusMatch.Is(header.Status, RequisitionStatuses.Approved))
            {
                header.SetFlowStatus(RequisitionStatuses.Sourcing, now, header.IsLocked);
                requisitions.Update(header);
            }
        }
    }

    private async Task ReleaseCoreAsync(IReadOnlyDictionary<Guid, decimal> quantities, Guid? excludingRfqId, CancellationToken cancellationToken)
    {
        if (quantities.Count == 0)
        {
            return;
        }

        var ids = quantities.Keys.ToList();
        var rows = await TrackedEntities.LoadAsync(requisitionLines, ids, cancellationToken).ConfigureAwait(false);
        foreach (var line in rows)
        {
            line.ReleaseFromRfq(Round(quantities[line.Id]));
            requisitionLines.Update(line);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        await ReconcileHeadersAsync([.. rows.Select(l => l.PurchaseRequisitionId).Distinct()], excludingRfqId, cancellationToken).ConfigureAwait(false);
    }

    private async Task ReconcileHeadersAsync(List<Guid> headerIds, Guid? excludingRfqId, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        foreach (var header in await TrackedEntities.LoadAsync(requisitions, headerIds, cancellationToken).ConfigureAwait(false))
        {
            if (!StatusMatch.Is(header.Status, RequisitionStatuses.Sourcing))
            {
                continue;
            }

            var lines = await requisitionLines.ListAsync(l => l.PurchaseRequisitionId == header.Id, cancellationToken).ConfigureAwait(false);
            var lineIds = lines.Select(l => l.Id).ToList();
            var anyActiveLine = lines.Any(l => StatusMatch.In(l.SourcingStatus, RequisitionLineStatuses.InQuotation, RequisitionLineStatuses.Ordered));
            var siblings = await rfqLines.ListAsync(l => l.PurchaseRequisitionLineId != null && lineIds.Contains(l.PurchaseRequisitionLineId.Value) && l.RfqId != excludingRfqId, cancellationToken).ConfigureAwait(false);
            var activeRfqIds = siblings.Select(l => l.RfqId).Distinct().ToList();
            var otherActiveRfq = await rfqs.AnyAsync(r => activeRfqIds.Contains(r.Id) && r.Status != RfqStatuses.Cancelled && r.Status != RfqStatuses.Expired, cancellationToken).ConfigureAwait(false);
            if (!anyActiveLine && !otherActiveRfq)
            {
                header.SetFlowStatus(RequisitionStatuses.Approved, now, header.IsLocked);
                requisitions.Update(header);
            }
        }
    }

    private async Task MarkOrderedCoreAsync(Rfq rfq, CancellationToken cancellationToken)
    {
        var lines = await rfqLines.ListAsync(l => l.RfqId == rfq.Id, cancellationToken).ConfigureAwait(false);
        var linked = lines.Where(l => l.PurchaseRequisitionLineId is not null).ToList();
        var affected = new HashSet<Guid>();
        if (rfq.PurchaseRequisitionId is { } single)
        {
            _ = affected.Add(single);
        }

        if (linked.Count == 0)
        {
            await MarkWholeRequisitionAsync(rfq, cancellationToken).ConfigureAwait(false);
            return;
        }

        var lineIds = linked.Select(l => l.PurchaseRequisitionLineId!.Value).Distinct().ToList();
        var requisitionRows = (await TrackedEntities.LoadAsync(requisitionLines, lineIds, cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        foreach (var line in linked.Where(l => l.AwardedBidLineId is not null))
        {
            if (requisitionRows.GetValueOrDefault(line.PurchaseRequisitionLineId!.Value) is { } target)
            {
                target.MarkOrdered(line.Quantity);
                requisitionLines.Update(target);
                _ = affected.Add(target.PurchaseRequisitionId);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await OrderCompletedHeadersAsync([.. affected], cancellationToken).ConfigureAwait(false);
    }

    private async Task MarkWholeRequisitionAsync(Rfq rfq, CancellationToken cancellationToken)
    {
        if (rfq.PurchaseRequisitionId is not { } id || await requisitions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is not { } header)
        {
            return;
        }

        header.SetFlowStatus(RequisitionStatuses.Ordered, clock.UtcNow, header.IsLocked);
        requisitions.Update(header);
        var lineIds = (await requisitionLines.ListAsync(l => l.PurchaseRequisitionId == id, cancellationToken).ConfigureAwait(false)).Select(l => l.Id);
        foreach (var line in await TrackedEntities.LoadAsync(requisitionLines, lineIds, cancellationToken).ConfigureAwait(false))
        {
            line.MarkOrdered(line.Quantity);
            requisitionLines.Update(line);
        }
    }

    private async Task OrderCompletedHeadersAsync(List<Guid> headerIds, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        foreach (var header in await TrackedEntities.LoadAsync(requisitions, headerIds, cancellationToken).ConfigureAwait(false))
        {
            var lines = await requisitionLines.ListAsync(l => l.PurchaseRequisitionId == header.Id, cancellationToken).ConfigureAwait(false);
            if (lines.All(l => StatusMatch.Is(l.SourcingStatus, RequisitionLineStatuses.Ordered)))
            {
                header.SetFlowStatus(RequisitionStatuses.Ordered, now, header.IsLocked);
                requisitions.Update(header);
            }
        }
    }
}
