// <copyright file="PurchaseOrderLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Purchases.Orders;

/// <summary>
/// A purchase order line of a request body, before validation: a missing mandatory value is reported by the validator.
/// </summary>
/// <param name="ProductId">The linked product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity (greater than zero).</param>
/// <param name="UnitPrice">The unit price (not negative).</param>
/// <param name="TaxRate">The VAT rate percentage (0 to 100).</param>
public sealed record PurchaseOrderLineInput(Guid? ProductId, string? Description, decimal? Quantity, decimal? UnitPrice, decimal? TaxRate);
