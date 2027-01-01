// <copyright file="ConsignmentLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The quantities of the lot positions.
/// </summary>
/// <param name="lots">The lots.</param>
/// <param name="clock">The clock.</param>
public sealed class ConsignmentLedger(IRepository<ConsignmentLotPosition> lots, IDateTimeProvider clock)
{
    /// <summary>The balances of lots.</summary>
    /// <param name="rows">The lots.</param>
    /// <returns>The balances.</returns>
    public static IReadOnlyList<LotBalance> Balances(IEnumerable<ConsignmentLotPosition> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return [.. rows.Select(l => new LotBalance(l.Id, l.ProductId, l.DeliveryDate, l.RemainingQuantity, l.UnitPrice, l.TaxRate, l.SourceDdtNumber, l.SourceDdtDate, l.BatchOrSerialNumber))];
    }

    /// <summary>The lots that still hold goods, oldest delivery first.</summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="productId">The product, or null for all.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lots.</returns>
    public async Task<IReadOnlyList<ConsignmentLotPosition>> OpenLotsAsync(Guid agreementId, Guid? productId, CancellationToken cancellationToken)
    {
        string[] open = [.. ConsignmentVocabulary.OpenLotStatuses];
        var rows = await lots.ListAsync(
            l => l.AgreementId == agreementId && open.Contains(l.Status) && (productId == null || l.ProductId == productId),
            cancellationToken).ConfigureAwait(false);

        // The quantity is compared in memory: SQLite does not compare decimals natively.
        return [.. rows.Where(l => l.RemainingQuantity > 0m).OrderBy(l => l.DeliveryDate).ThenBy(l => l.CreatedAt).ThenBy(l => l.Id)];
    }

    /// <summary>Records a consumption.</summary>
    /// <param name="lot">The lot.</param>
    /// <param name="quantity">The quantity.</param>
    public void Consume(ConsignmentLotPosition lot, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(lot);
        Take(lot, quantity);
        lot.ConsumedQuantity += quantity;
        lots.Update(lot);
    }

    /// <summary>Records a return.</summary>
    /// <param name="lot">The lot.</param>
    /// <param name="quantity">The quantity.</param>
    public void GiveBack(ConsignmentLotPosition lot, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(lot);
        Take(lot, quantity);
        lot.ReturnedQuantity += quantity;
        lots.Update(lot);
    }

    /// <summary>Consumes what is left because the deadline passed.</summary>
    /// <param name="lot">The lot.</param>
    /// <param name="quantity">The quantity, the whole open quantity.</param>
    public void Expire(ConsignmentLotPosition lot, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(lot);
        Consume(lot, quantity);
        lot.Status = ConsignmentVocabulary.LotExpiredInvoiced;
    }

    private void Take(ConsignmentLotPosition lot, decimal quantity)
    {
        if (quantity <= 0m)
        {
            throw ConsignmentViolations.Rule("QUANTITY_POSITIVE");
        }

        if (quantity > lot.RemainingQuantity)
        {
            throw ConsignmentViolations.Rule("INSUFFICIENT_OPEN_QUANTITY", ("requested", quantity), ("available", lot.RemainingQuantity));
        }

        lot.RemainingQuantity -= quantity;
        lot.Status = lot.RemainingQuantity == 0m ? ConsignmentVocabulary.LotClosed : ConsignmentVocabulary.LotPartiallyConsumed;
        lot.ClosedAt = lot.RemainingQuantity == 0m ? clock.UtcNow : null;
        lot.Revision++;
    }
}
