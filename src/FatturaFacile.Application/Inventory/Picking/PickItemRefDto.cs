// <copyright file="PickItemRefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// The stock item of a pick line.
/// </summary>
/// <param name="Id">The stock item.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
public sealed record PickItemRefDto(Guid Id, string Sku, string Name);
