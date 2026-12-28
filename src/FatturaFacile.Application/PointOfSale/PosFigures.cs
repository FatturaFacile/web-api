// <copyright file="PosFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Computes the figures of a shift.</summary>
/// <param name="orders">The orders.</param>
/// <param name="lines">The order lines.</param>
/// <param name="payments">The payment lines.</param>
/// <param name="movements">The drawer movements.</param>
public sealed class PosFigures(IRepository<PosOrder> orders, IRepository<PosOrderLine> lines, IRepository<PosPaymentLine> payments, IRepository<PosCashMovement> movements)
{
    /// <summary>Sums a shift.</summary>
    /// <param name="session">The shift.</param>
    /// <param name="data">Its sales.</param>
    /// <returns>The figures, with the expected cash.</returns>
    public static PosFiguresDto Compute(PosSession session, PosShiftData data)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(data);
        decimal Moved(string type) => data.Movements.Where(m => string.Equals(m.Type, type, StringComparison.Ordinal)).Sum(m => m.Amount);
        var cashSales = data.Payments.Where(p => string.Equals(p.TenderType, PosTenderTypes.Cash, StringComparison.Ordinal)).Sum(p => p.Amount);
        var cash = new PosCashSummaryDto
        {
            OpeningCashFloat = session.OpeningFloat,
            CashSales = cashSales,
            CashIn = Moved(PosCashMovementTypes.CashIn),
            CashOut = Moved(PosCashMovementTypes.CashOut),
            SafeDrops = Moved(PosCashMovementTypes.SafeDrop),
            CashRefunds = Moved(PosCashMovementTypes.CashRefund),
        };
        return new PosFiguresDto
        {
            OrdersCount = data.Orders.Count,
            InvoicedOrdersCount = data.Orders.Count(o => string.Equals(o.Status, PosOrderStatuses.Invoiced, StringComparison.Ordinal)),
            ParkedOrdersCount = data.ParkedCount,
            GrossTotal = data.Orders.Sum(o => o.TotalGross),
            NetTotal = data.Orders.Sum(o => o.SubtotalNet),
            VatTotal = data.Orders.Sum(o => o.TotalVat),
            RoundingTotal = data.Orders.Sum(o => o.CashRoundingAdjustment),
            ByTender =
            [
                .. data.Payments.GroupBy(p => p.TenderType, StringComparer.Ordinal)
                    .OrderBy(g => g.Key, StringComparer.Ordinal)
                    .Select(g => new PosTenderTotalDto(g.Key, g.Sum(p => p.Amount), g.Count())),
            ],
            VatBreakdown = PosTotals.ByRate(data.Lines),
            Cash = cash with { ExpectedClosingCash = cash.OpeningCashFloat + cash.CashSales + cash.CashIn - cash.CashOut - cash.SafeDrops - cash.CashRefunds },
        };
    }

    /// <summary>Loads the sales of a shift.</summary>
    /// <param name="sessionId">The shift.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sales.</returns>
    public async Task<PosShiftData> LoadAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        var all = await orders.ListAsync(o => o.PosSessionId == sessionId, cancellationToken).ConfigureAwait(false);
        var settled = all.Where(o => PosOrderStatuses.IsSettled(o.Status)).ToList();
        var ids = settled.Select(o => o.Id).ToArray();
        return new PosShiftData(
            settled,
            await lines.ListAsync(l => ids.Contains(l.PosOrderId), cancellationToken).ConfigureAwait(false),
            await payments.ListAsync(p => ids.Contains(p.PosOrderId), cancellationToken).ConfigureAwait(false),
            await movements.ListAsync(m => m.PosSessionId == sessionId, cancellationToken).ConfigureAwait(false),
            all.Count(o => string.Equals(o.Status, PosOrderStatuses.Parked, StringComparison.Ordinal)));
    }
}
