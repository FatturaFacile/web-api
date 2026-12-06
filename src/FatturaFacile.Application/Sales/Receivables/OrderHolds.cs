// <copyright file="OrderHolds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// Places and releases the credit holds of the sales orders (Laravel "CustomerCreditService::placeHold" and "releaseHold").
/// </summary>
/// <param name="holds">The holds of the orders.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class OrderHolds(
    IRepository<SalesOrderHold> holds,
    IRepository<SalesOrder> orders,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Places a hold on an order and puts the order on hold; nothing is saved.
    /// </summary>
    /// <param name="order">The order (a tracked instance).</param>
    /// <param name="holdType">The kind of hold.</param>
    /// <param name="reason">Why the order is held.</param>
    /// <param name="userId">The user who confirmed the order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new hold.</returns>
    /// <exception cref="BusinessRuleViolationException">The order cannot be put on hold from its status.</exception>
    public Task<SalesOrderHold> PlaceAsync(SalesOrder order, string holdType, string reason, Guid? userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return PlaceCoreAsync(order, holdType, reason, userId, cancellationToken);
    }

    /// <summary>
    /// Releases a hold; when it was the last active hold of its order, the order is confirmed and marked as approved.
    /// </summary>
    /// <param name="holdId">The hold.</param>
    /// <param name="userId">The user who releases it.</param>
    /// <param name="notes">The release notes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The released hold.</returns>
    /// <exception cref="EntityNotFoundException">The hold does not exist.</exception>
    /// <exception cref="RequestValidationException">The hold is not active.</exception>
    public async Task<SalesOrderHold> ReleaseAsync(Guid holdId, Guid? userId, string? notes, CancellationToken cancellationToken)
    {
        var hold = await holds.GetByIdAsync(holdId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesOrderHold), holdId);
        if (!hold.IsActive)
        {
            throw RequestValidationException.ForField("status", "The hold is not active.");
        }

        hold.Release(clock.UtcNow, userId, notes);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var order = await orders.GetByIdAsync(hold.SalesOrderId, cancellationToken).ConfigureAwait(false);
        if (order is null)
        {
            return hold;
        }

        var stillHeld = await holds.AnyAsync(h => h.SalesOrderId == order.Id && h.Status == CreditStatuses.HoldActive, cancellationToken).ConfigureAwait(false);
        if (!stillHeld)
        {
            order.ReleaseCreditHold(clock.UtcNow);
            orders.Update(order);
        }

        return hold;
    }

    private async Task<SalesOrderHold> PlaceCoreAsync(SalesOrder order, string holdType, string reason, Guid? userId, CancellationToken cancellationToken)
    {
        order.PlaceOnCreditHold(reason);
        var hold = new SalesOrderHold(order.Id, holdType, reason, clock.UtcNow);
        hold.PlacedByUser(userId);
        hold.AssignTenant(order.TenantId);
        await holds.AddAsync(hold, cancellationToken).ConfigureAwait(false);
        return hold;
    }
}
