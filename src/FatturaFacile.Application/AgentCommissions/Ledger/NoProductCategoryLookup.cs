// <copyright file="NoProductCategoryLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// The lookup used while the product catalogue is not ported: no product has a category.
/// </summary>
public sealed class NoProductCategoryLookup : IProductCategoryLookup
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<Guid, Guid>> CategoriesOfAsync(IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<Guid, Guid>>(new Dictionary<Guid, Guid>());
}
