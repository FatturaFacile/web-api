// <copyright file="PushProduct.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// A product to publish on a shop: simple, or variable with its variants.
/// </summary>
/// <param name="LocalId">The product in the ERP.</param>
/// <param name="Sku">The stock keeping unit.</param>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="Price">The sale price.</param>
/// <param name="Stock">The quantity in stock (0 for a variable product, whose variants carry the stock).</param>
/// <param name="Variants">The variants; empty for a simple product.</param>
public sealed record PushProduct(Guid LocalId, string Sku, string Name, string Description, decimal Price, decimal Stock, IReadOnlyList<PushVariant> Variants)
{
    /// <summary>Gets a value indicating whether the product has variants.</summary>
    public bool IsVariable => Variants.Count > 0;
}
