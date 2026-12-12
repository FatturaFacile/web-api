// <copyright file="IInventoryLandedCostBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// The fields of the body of "POST landed-costs" and "POST landed-costs/preview".
/// </summary>
public interface IInventoryLandedCostBody
{
    /// <summary>Gets the date of the document (required).</summary>
    public Optional<DateOnly?> DocumentDate { get; }

    /// <summary>Gets the cost type: "freight", "customs_duty", "insurance", "brokerage" or "other" (required).</summary>
    public Optional<string?> CostType { get; }

    /// <summary>Gets the allocation key: "value", "weight", "volume" or "quantity" (required).</summary>
    public Optional<string?> AllocationKey { get; }

    /// <summary>Gets the three-letter currency (required).</summary>
    public Optional<string?> Currency { get; }

    /// <summary>Gets the rate to the company currency (greater than zero, 1 when left out).</summary>
    public Optional<decimal?> ExchangeRate { get; }

    /// <summary>Gets the amount (required, greater than zero, two decimals).</summary>
    public Optional<decimal?> TotalAmount { get; }

    /// <summary>Gets the supplier invoice that billed the cost.</summary>
    public Optional<Guid?> SupplierInvoiceId { get; }

    /// <summary>Gets the notes (at most 2000 characters).</summary>
    public Optional<string?> Notes { get; }

    /// <summary>Gets the goods receipts to spread the cost over (required without purchase orders).</summary>
    public Optional<IReadOnlyList<string>?> ReceiptIds { get; }

    /// <summary>Gets the purchase orders whose receipts the cost is spread over (required without receipts).</summary>
    public Optional<IReadOnlyList<string>?> PurchaseOrderIds { get; }
}
