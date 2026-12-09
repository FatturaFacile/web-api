// <copyright file="IProductCategoryLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// Reads the product category of the products of an invoice (Laravel reads "products.category_id"). The product catalogue is not
/// ported yet and its table is not part of the model, so the default implementation knows no category and a rule limited to a
/// category never matches an accrued line until the catalogue slice registers a real lookup.
/// </summary>
public interface IProductCategoryLookup
{
    /// <summary>Gets the category of some products.</summary>
    /// <param name="productIds">The products.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The category of each product that has one, by product.</returns>
    public Task<IReadOnlyDictionary<Guid, Guid>> CategoriesOfAsync(IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken);
}
