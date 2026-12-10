// <copyright file="LabelCell.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Barcodes;

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// The printable content of one label.
/// </summary>
/// <param name="Name">The product name.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Brand">The brand name.</param>
/// <param name="Price">The formatted price with its currency.</param>
/// <param name="PriceNote">The tax note of the price ("incl. VAT" or "excl. VAT").</param>
/// <param name="Symbol">The encoded barcode.</param>
public sealed record LabelCell(string Name, string Sku, string? Brand, string? Price, string? PriceNote, BarcodeSymbol? Symbol);
