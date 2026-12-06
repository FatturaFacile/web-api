// <copyright file="IGrIrInvoicedQuantityReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Reads the quantity of the supplier invoices per order line up to a date: the invoices dated up to the date whose current
/// matching run is not blocked, credit notes (TD04) excluded. The invoice matching is a later slice, so the default
/// implementation reports nothing invoiced; that slice registers its own reader.
/// </summary>
public interface IGrIrInvoicedQuantityReader
{
    /// <summary>
    /// Returns the invoiced quantity of the order lines.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="asOf">The last day counted.</param>
    /// <param name="orderLineIds">The order lines to read.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoiced quantity of every line that has some.</returns>
    public Task<IReadOnlyDictionary<Guid, decimal>> ReadAsync(Guid tenantId, DateOnly asOf, IReadOnlyCollection<Guid> orderLineIds, CancellationToken cancellationToken);
}
