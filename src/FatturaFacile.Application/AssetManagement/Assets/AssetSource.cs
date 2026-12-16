// <copyright file="AssetSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>The data an asset takes from the purchase document line it is registered from.</summary>
/// <param name="Description">The description of the line.</param>
/// <param name="Cost">The net total of the line.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="PurchaseOrderId">The purchase order, for an order item.</param>
/// <param name="PurchaseOrderItemId">The purchase order item.</param>
/// <param name="PurchaseInvoiceId">The supplier invoice, for an invoice line.</param>
/// <param name="PurchaseInvoiceLineId">The supplier invoice line.</param>
/// <param name="PurchaseInvoiceNumber">The number of the supplier invoice.</param>
/// <param name="CostAccountId">The cost account of the invoice line.</param>
/// <param name="Date">The date of the document.</param>
/// <param name="Currency">The currency of the document.</param>
public sealed record AssetSource(
    string Description,
    decimal Cost,
    Guid? SupplierId,
    Guid? PurchaseOrderId,
    Guid? PurchaseOrderItemId,
    Guid? PurchaseInvoiceId,
    Guid? PurchaseInvoiceLineId,
    string? PurchaseInvoiceNumber,
    Guid? CostAccountId,
    DateOnly? Date,
    string Currency);
