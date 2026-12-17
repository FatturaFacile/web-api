// <copyright file="IPurchaseBudgetControl.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>The spend lock and commitment sync of purchasing.</summary>
public interface IPurchaseBudgetControl
{
    /// <summary>Refuses a requisition the budget does not allow; a warning is logged and saved by the caller.</summary>
    /// <param name="requisition">The requisition.</param>
    /// <param name="stage">The stage.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task.</returns>
    public Task CheckAsync(PurchaseRequisition requisition, string stage, CancellationToken cancellationToken);

    /// <summary>Refuses an order the budget does not allow; a warning is logged and saved by the caller.</summary>
    /// <param name="order">The order.</param>
    /// <param name="stage">The stage.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task.</returns>
    public Task CheckAsync(PurchaseOrder order, string stage, CancellationToken cancellationToken);

    /// <summary>Brings the commitment in line with a saved requisition.</summary>
    /// <param name="requisition">The requisition.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task.</returns>
    public Task SyncAsync(PurchaseRequisition requisition, CancellationToken cancellationToken);

    /// <summary>Brings the commitment in line with a saved order.</summary>
    /// <param name="order">The order.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task.</returns>
    public Task SyncAsync(PurchaseOrder order, CancellationToken cancellationToken);
}
