// <copyright file="CmmsPlanPartDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>A spare part a plan needs.</summary>
/// <param name="ProductId">The product.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record CmmsPlanPartDto(Guid ProductId, string? Sku, string? Name, decimal Quantity);
