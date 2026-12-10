// <copyright file="GetProductVariantQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// Gets a variant with its calculated stock.
/// </summary>
/// <param name="VariantId">The variant.</param>
public sealed record GetProductVariantQuery(Guid VariantId) : IQuery<ProductVariantDto>;
