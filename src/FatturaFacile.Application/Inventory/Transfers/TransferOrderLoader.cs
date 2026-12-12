// <copyright file="TransferOrderLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Loads a transfer order for an operation and checks its status (the legacy "TransferOrderService::lock").
/// </summary>
/// <param name="orders">The transfer orders.</param>
public sealed class TransferOrderLoader(IRepository<TransferOrder> orders)
{
    /// <summary>
    /// Loads an order that has one of the statuses.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="statuses">The statuses the operation needs.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked order.</returns>
    /// <exception cref="EntityNotFoundException">There is no such order.</exception>
    /// <exception cref="BusinessRuleViolationException">The order has another status.</exception>
    public Task<TransferOrder> LoadAsync(Guid id, string[] statuses, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(statuses);
        return LoadCoreAsync(id, statuses, cancellationToken);
    }

    private async Task<TransferOrder> LoadCoreAsync(Guid id, string[] statuses, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(TransferOrder), id);
        return order.IsIn(statuses) ? order : throw InventoryTransferErrors.Status(order.Status, statuses);
    }
}
