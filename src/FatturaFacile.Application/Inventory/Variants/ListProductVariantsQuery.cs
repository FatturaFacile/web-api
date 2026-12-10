// <copyright file="ListProductVariantsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// Lists the variants of a parent product with their calculated stock, ordered by SKU.
/// </summary>
/// <param name="ParentId">The parent product.</param>
public sealed record ListProductVariantsQuery(Guid ParentId) : IQuery<IReadOnlyList<ProductVariantDto>>;
