// <copyright file="CmmsReorderProductDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Reorders;

/// <summary>The product of a reorder request.</summary>
/// <param name="Id">The product.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
public sealed record CmmsReorderProductDto(Guid Id, string Sku, string Name);
