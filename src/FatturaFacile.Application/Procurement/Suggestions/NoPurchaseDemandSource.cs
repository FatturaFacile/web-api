// <copyright file="NoPurchaseDemandSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Suggestions;

/// <summary>
/// The default demand source: there is no stock or MRP module, so nothing has to be bought.
/// </summary>
public sealed class NoPurchaseDemandSource : IPurchaseDemandSource
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PurchaseDemand>> ListAsync(DateOnly today, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PurchaseDemand>>([]);
}
