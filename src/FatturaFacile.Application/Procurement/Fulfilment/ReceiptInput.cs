// <copyright file="ReceiptInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// The fields of a goods receipt request (Laravel "ProcessGoodsReceiptRequest"), reusable by every flow that receives goods
/// against an order.
/// </summary>
public sealed record ReceiptInput
{
    /// <summary>
    /// Gets the reference of the delivery note of the supplier (at most 100 characters).
    /// </summary>
    public string? SupplierDeliveryNoteRef { get; init; }

    /// <summary>
    /// Gets the day the goods arrived.
    /// </summary>
    public DateOnly? ReceivedDate { get; init; }

    /// <summary>
    /// Gets the warehouse the goods go to.
    /// </summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>
    /// Gets a value indicating whether the goods wait for a quality inspection.
    /// </summary>
    public bool InspectionRequired { get; init; }

    /// <summary>
    /// Gets the inspection status of a receipt that needs no inspection (passed, failed or conditional).
    /// </summary>
    public string? InspectionStatus { get; init; }

    /// <summary>
    /// Gets the notes (at most 2000 characters).
    /// </summary>
    public string? Notes { get; init; }

    /// <summary>
    /// Gets the receipt number, which a request must not send (the series gives it).
    /// </summary>
    public string? ReceiptNumber { get; init; }

    /// <summary>
    /// Gets a value indicating whether a buyer approved a receipt beyond the over-receipt tolerance.
    /// </summary>
    public bool OverToleranceApproved { get; init; }

    /// <summary>
    /// Gets the received lines.
    /// </summary>
    public IReadOnlyList<ReceiptLineInput>? Lines { get; init; }
}
