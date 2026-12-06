// <copyright file="PurchaseOrderReference.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// A purchase order number found on an invoice.
/// </summary>
/// <param name="Value">The order number.</param>
/// <param name="Source">Where it was found ("xml" for a FatturaPA order block, "ebill" for the order elements of a Swiss eBill).</param>
public sealed record PurchaseOrderReference(string Value, string Source);
