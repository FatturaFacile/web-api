// <copyright file="PosCashDrawer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The cash a drawer should hold.</summary>
/// <param name="orders">The orders.</param>
/// <param name="payments">The payment lines.</param>
/// <param name="movements">The drawer movements.</param>
public sealed class PosCashDrawer(IRepository<PosOrder> orders, IRepository<PosPaymentLine> payments, IRepository<PosCashMovement> movements)
{
    /// <summary>Opening float plus cash sales (net of change) plus cash in, minus cash out and safe drops.</summary>
    /// <param name="session">The shift.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The expected cash.</returns>
    public Task<decimal> ExpectedCashAsync(PosSession session, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        return ExpectedCashCoreAsync(session, cancellationToken);
    }

    private async Task<decimal> ExpectedCashCoreAsync(PosSession session, CancellationToken cancellationToken)
    {
        var paid = await orders.ListAsync(
            o => o.PosSessionId == session.Id && (o.Status == PosOrderStatuses.Paid || o.Status == PosOrderStatuses.Invoiced),
            cancellationToken).ConfigureAwait(false);
        var orderIds = paid.Select(o => o.Id).ToArray();
        var cash = await payments.ListAsync(p => orderIds.Contains(p.PosOrderId) && p.TenderType == PosTenderTypes.Cash, cancellationToken).ConfigureAwait(false);
        var moved = await movements.ListAsync(m => m.PosSessionId == session.Id, cancellationToken).ConfigureAwait(false);
        return session.OpeningFloat
            + cash.Sum(p => p.Amount)
            + moved.Sum(m => string.Equals(m.Type, PosCashMovementTypes.CashIn, StringComparison.Ordinal) ? m.Amount : -m.Amount);
    }
}
