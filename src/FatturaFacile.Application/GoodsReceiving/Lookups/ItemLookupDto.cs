// <copyright file="ItemLookupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Lookups;

/// <summary>
/// A stock item found by the receiving workbench.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
/// <param name="Barcode">The EAN-13 barcode, or the custom one.</param>
public sealed record ItemLookupDto(Guid Id, string Sku, string Name, string? Barcode);
