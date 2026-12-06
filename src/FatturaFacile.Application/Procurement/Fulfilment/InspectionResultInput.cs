// <copyright file="InspectionResultInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// The inspection outcome of one receipt line: the quantity released from quarantine.
/// </summary>
public sealed record InspectionResultInput
{
    /// <summary>
    /// Gets the receipt line that was inspected.
    /// </summary>
    public Guid? PurchaseReceiptLineId { get; init; }

    /// <summary>
    /// Gets the quantity released from quarantine (between zero and the accepted quantity that was not returned).
    /// </summary>
    public decimal? QuantityReleased { get; init; }

    /// <summary>
    /// Gets the notes of the inspector.
    /// </summary>
    public string? Notes { get; init; }
}
