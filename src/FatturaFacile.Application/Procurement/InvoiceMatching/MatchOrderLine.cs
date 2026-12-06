// <copyright file="MatchOrderLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// An order line with the catalogue data the alignment of invoice lines needs.
/// </summary>
/// <param name="Line">The order line.</param>
/// <param name="SupplierPartNumber">The part number of the supplier, when the line points to a catalogue entry.</param>
/// <param name="InternalSku">The internal SKU of the catalogue entry.</param>
/// <param name="ItemCategory">The item category of the catalogue entry.</param>
public sealed record MatchOrderLine(PurchaseOrderLine Line, string? SupplierPartNumber, string? InternalSku, string? ItemCategory);
