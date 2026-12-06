// <copyright file="ICallOffOrderWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Writes the call-off purchase order of a framework agreement (numbering, tax, totals); see
/// <see cref="PurchaseOrders.PurchaseOrderCallOffWriter"/>.
/// </summary>
public interface ICallOffOrderWriter
{
    /// <summary>
    /// Creates the draft purchase order of a call-off.
    /// </summary>
    /// <param name="draft">The order that passed the rules of the agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created order.</returns>
    public Task<CallOffOrderDto> CreateAsync(CallOffOrderDraft draft, CancellationToken cancellationToken);
}
