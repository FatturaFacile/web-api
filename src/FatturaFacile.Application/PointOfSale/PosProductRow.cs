// <copyright file="PosProductRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>A sellable product.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
/// <param name="Barcode">The first barcode.</param>
/// <param name="Barcodes">Every barcode.</param>
/// <param name="CategoryId">The category.</param>
/// <param name="UnitPriceNet">The net unit price.</param>
/// <param name="VatRate">The VAT rate.</param>
/// <param name="VatRateId">The VAT code matching the rate.</param>
/// <param name="TrackInventory">Whether stock is tracked.</param>
/// <param name="TrackingType">"none", "lot" or "serial".</param>
/// <param name="StockQuantity">The available quantity in the warehouse.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="ParentId">The parent product.</param>
/// <param name="IsVariant">Whether it is a variant.</param>
public sealed record PosProductRow(Guid Id, string Sku, string Name, string? Barcode, IReadOnlyList<string> Barcodes, Guid? CategoryId, decimal UnitPriceNet, decimal VatRate, Guid? VatRateId, bool TrackInventory, string TrackingType, decimal StockQuantity, string Uom, Guid? ParentId, bool IsVariant);
