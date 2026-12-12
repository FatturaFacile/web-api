// <copyright file="CrossDockStockItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// The stock item of a cross-dock line.
/// </summary>
public sealed record CrossDockStockItemDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the stock keeping unit.</summary>
    public string Sku { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;
}
