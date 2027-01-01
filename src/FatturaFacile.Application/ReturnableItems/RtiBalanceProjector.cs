// <copyright file="RtiBalanceProjector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Recomputes what a counterparty holds of a container type.</summary>
/// <param name="movements">Custody movements of the company.</param>
/// <param name="allocations">Links between returns and the dispatches they close.</param>
/// <param name="balances">Custody balances of the company.</param>
/// <param name="calendar">Calendar of the company.</param>
/// <param name="unitOfWork">Saves the changes.</param>
public sealed class RtiBalanceProjector(
    IRepository<RtiCustodyMovement> movements,
    IRepository<RtiMovementAllocation> allocations,
    IRepository<RtiCustodyBalance> balances,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
{
    /// <summary>Refreshes one balance; pending changes are saved first.</summary>
    /// <param name="counterpartyType">Counterparty kind: customer, supplier or carrier.</param>
    /// <param name="counterpartyId">Identifier of the counterparty contact.</param>
    /// <param name="typeId">Identifier of the container type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that ends when the work is done.</returns>
    public async Task RefreshAsync(string counterpartyType, Guid counterpartyId, Guid typeId, CancellationToken cancellationToken)
    {
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var all = await movements.ListAsync(
            m => m.CounterpartyType == counterpartyType && m.CounterpartyId == counterpartyId && m.ContainerTypeId == typeId,
            cancellationToken).ConfigureAwait(false);
        var open = all.Where(m => !m.IsFullyClosed && m.RemainingOpenQuantity > 0m && RtiVocabulary.OpeningMovements.Contains(m.MovementType, StringComparer.Ordinal)).ToList();
        var accrued = open.Sum(m => DemurrageMath.Amount(
            m.RemainingOpenQuantity,
            DemurrageMath.BillableDays(DemurrageMath.DaysHeld(m.MovementDate, today), m.FreeDaysApplied, m.GraceDaysApplied, m.DemurrageBilledDays),
            m.DailyRateApplied));
        var byId = all.ToDictionary(m => m.Id);
        var ids = byId.Keys.ToList();
        var unbilled = await allocations.ListAsync(a => a.BillingId == null && ids.Contains(a.OutboundMovementId), cancellationToken).ConfigureAwait(false);
        accrued += unbilled.Sum(a => DemurrageMath.Amount(
            a.Quantity,
            DemurrageMath.BillableDays(a.DaysHeld, byId[a.OutboundMovementId].FreeDaysApplied, byId[a.OutboundMovementId].GraceDaysApplied, a.AlreadyBilledDays),
            byId[a.OutboundMovementId].DailyRateApplied));

        var existing = await balances.ListAsync(
            b => b.CounterpartyType == counterpartyType && b.CounterpartyId == counterpartyId && b.ContainerTypeId == typeId,
            cancellationToken).ConfigureAwait(false);
        var balance = existing.Count > 0
            ? existing[0]
            : new RtiCustodyBalance { CounterpartyType = counterpartyType, CounterpartyId = counterpartyId, ContainerTypeId = typeId };
        balance.QuantityInCustody = open.Sum(m => m.RemainingOpenQuantity);
        balance.SerializedUnitsCount = open.Count(m => m.UnitId is not null);
        balance.OverdueQuantity = open.Where(m => DemurrageMath.DaysHeld(m.MovementDate, today) > m.FreeDaysApplied + m.GraceDaysApplied).Sum(m => m.RemainingOpenQuantity);
        balance.AccruedUnbilledDemurrage = accrued;
        balance.LastMovementOn = open.Count > 0 ? open.Max(m => m.MovementDate) : balance.LastMovementOn;
        if (existing.Count > 0)
        {
            balances.Update(balance);
        }
        else
        {
            await balances.AddAsync(balance, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
