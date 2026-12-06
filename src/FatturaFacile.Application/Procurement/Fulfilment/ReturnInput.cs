// <copyright file="ReturnInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// The fields of a purchase return request (Laravel "ProcessPurchaseReturnRequest"), reusable by every flow that returns
/// received goods.
/// </summary>
public sealed record ReturnInput
{
    /// <summary>
    /// Gets the receipt the goods come from.
    /// </summary>
    public Guid? PurchaseReceiptId { get; init; }

    /// <summary>
    /// Gets the supplier, which must be the supplier of the order when given.
    /// </summary>
    public Guid? SupplierId { get; init; }

    /// <summary>
    /// Gets the day of the return.
    /// </summary>
    public DateOnly? ReturnDate { get; init; }

    /// <summary>
    /// Gets the return type (credit or replacement; credit when empty).
    /// </summary>
    public string? ReturnType { get; init; }

    /// <summary>
    /// Gets the reason (at most 255 characters).
    /// </summary>
    public string? Reason { get; init; }

    /// <summary>
    /// Gets the notes (at most 2000 characters).
    /// </summary>
    public string? Notes { get; init; }

    /// <summary>
    /// Gets the returned lines.
    /// </summary>
    public IReadOnlyList<ReturnLineInput>? Lines { get; init; }
}
