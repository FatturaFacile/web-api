// <copyright file="NoOpenProductionOrders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.WhereUsed;

/// <summary>The default: there are no production orders.</summary>
public sealed class NoOpenProductionOrders : IPlmOpenProductionOrders
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<OpenProductionOrderDto>> ListAsync(IReadOnlyCollection<Guid> itemIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<OpenProductionOrderDto>>([]);
}
