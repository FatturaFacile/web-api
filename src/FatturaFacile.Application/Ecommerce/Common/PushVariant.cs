// <copyright file="PushVariant.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// A variant of a product to publish on a shop.
/// </summary>
/// <param name="LocalId">The variant in the ERP.</param>
/// <param name="Sku">The stock keeping unit.</param>
/// <param name="Price">The sale price.</param>
/// <param name="Stock">The quantity in stock.</param>
/// <param name="Attributes">The options of the variant, by attribute name.</param>
public sealed record PushVariant(Guid LocalId, string Sku, decimal Price, decimal Stock, IReadOnlyDictionary<string, string> Attributes);
