// <copyright file="ProductionOrderStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionOrders.Common;

/// <summary>Loads production orders and moves them through their lifecycle.</summary>
/// <param name="orders">The orders.</param>
/// <param name="clock">The clock.</param>
public sealed class ProductionOrderStore(IRepository<ManufacturingProductionOrder> orders, IDateTimeProvider clock)
{
    private static readonly Dictionary<string, string[]> Transitions = new(StringComparer.Ordinal)
    {
        [ManufacturingProductionOrder.Planned] = [ManufacturingProductionOrder.Released, ManufacturingProductionOrder.Cancelled],
        [ManufacturingProductionOrder.Released] = [ManufacturingProductionOrder.InProgress, ManufacturingProductionOrder.Completed, ManufacturingProductionOrder.Cancelled],
        [ManufacturingProductionOrder.InProgress] = [ManufacturingProductionOrder.Completed, ManufacturingProductionOrder.Cancelled],
        [ManufacturingProductionOrder.Completed] = [ManufacturingProductionOrder.Closed],
    };

    /// <summary>Reads an order for a change.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The order does not exist.</exception>
    public async Task<ManufacturingProductionOrder> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ProductionOrderErrors.OrderNotFound();

    /// <summary>Reads an order that accepts postings.</summary>
    /// <param name="id">The identifier of an open order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The order does not exist.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The order does not accept postings.</exception>
    public async Task<ManufacturingProductionOrder> RequireOpenAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return order.IsOpen ? order : throw ProductionOrderErrors.Status(order.OrderNumber, order.Status);
    }

    /// <summary>Moves an order to a new status.</summary>
    /// <param name="order">The order.</param>
    /// <param name="status">The new status.</param>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The status does not allow the move.</exception>
    public void Transition(ManufacturingProductionOrder order, string status)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (!Transitions.TryGetValue(order.Status, out var allowed) || !allowed.Contains(status, StringComparer.Ordinal))
        {
            throw ProductionOrderErrors.Status(order.OrderNumber, order.Status);
        }

        order.Status = status;
        if (string.Equals(status, ManufacturingProductionOrder.InProgress, StringComparison.Ordinal))
        {
            order.ActualStartDate ??= clock.UtcNow;
        }
        else if (string.Equals(status, ManufacturingProductionOrder.Completed, StringComparison.Ordinal))
        {
            order.ActualEndDate = clock.UtcNow;
        }
    }

    /// <summary>A released order starts with its first posting.</summary>
    /// <param name="order">The order.</param>
    public void Touch(ManufacturingProductionOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (string.Equals(order.Status, ManufacturingProductionOrder.Released, StringComparison.Ordinal))
        {
            Transition(order, ManufacturingProductionOrder.InProgress);
        }
    }

    /// <summary>Marks the order as changed, advancing its concurrency version.</summary>
    /// <param name="order">The order.</param>
    public void Save(ManufacturingProductionOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        order.LockVersion++;
        orders.Update(order);
    }
}
