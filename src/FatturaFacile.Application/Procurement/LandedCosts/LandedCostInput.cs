// <copyright file="LandedCostInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// The fields of a landed cost request (Laravel "StoreLandedCostRequest"): cost_type, allocation_method, amount, currency,
/// cost_date, description, passive_invoice_id, supplier_id and purchase_receipt_ids.
/// </summary>
public sealed class LandedCostInput
{
    /// <summary>
    /// Gets the kind of cost.
    /// </summary>
    public string? CostType { get; init; }

    /// <summary>
    /// Gets the allocation method.
    /// </summary>
    public string? AllocationMethod { get; init; }

    /// <summary>
    /// Gets the amount to allocate (two decimals).
    /// </summary>
    public decimal? Amount { get; init; }

    /// <summary>
    /// Gets the currency code (default EUR).
    /// </summary>
    public string? Currency { get; init; }

    /// <summary>
    /// Gets the date of the cost.
    /// </summary>
    public DateOnly? CostDate { get; init; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the supplier invoice that carries the cost.
    /// </summary>
    public Guid? PassiveInvoiceId { get; init; }

    /// <summary>
    /// Gets the supplier that charged the cost.
    /// </summary>
    public Guid? SupplierId { get; init; }

    /// <summary>
    /// Gets the receipts the cost is allocated to, as the caller sent them.
    /// </summary>
    public IReadOnlyList<string>? PurchaseReceiptIds { get; init; }
}
