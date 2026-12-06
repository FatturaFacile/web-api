// <copyright file="StubPurchaseDemandSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Suggestions;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>A demand source that returns a fixed list.</summary>
/// <param name="demand">The demand to return.</param>
public sealed class StubPurchaseDemandSource(params PurchaseDemand[] demand) : IPurchaseDemandSource
{
    /// <inheritdoc />
    public Task<IReadOnlyList<PurchaseDemand>> ListAsync(DateOnly today, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PurchaseDemand>>(demand);
}
