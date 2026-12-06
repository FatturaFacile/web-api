// <copyright file="NoGrIrInvoicedQuantities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// The default invoiced-quantity reader: nothing is invoiced (the invoice matching is not ported yet).
/// </summary>
public sealed class NoGrIrInvoicedQuantities : IGrIrInvoicedQuantityReader
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<Guid, decimal>> ReadAsync(Guid tenantId, DateOnly asOf, IReadOnlyCollection<Guid> orderLineIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<Guid, decimal>>(new Dictionary<Guid, decimal>());
}
