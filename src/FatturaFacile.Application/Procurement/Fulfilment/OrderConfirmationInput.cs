// <copyright file="OrderConfirmationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// The fields of a supplier confirmation request (Laravel "StorePurchaseOrderConfirmationRequest").
/// </summary>
public sealed record OrderConfirmationInput
{
    /// <summary>
    /// Gets the number the supplier gave to the confirmation (at most 80 characters).
    /// </summary>
    public string? ConfirmationNumber { get; init; }

    /// <summary>
    /// Gets the day of the confirmation, written in any common date format (today when empty).
    /// </summary>
    public string? ConfirmedAt { get; init; }

    /// <summary>
    /// Gets the delivery day that applies to every line without its own, written in any common date format.
    /// </summary>
    public string? ConfirmedDeliveryDate { get; init; }

    /// <summary>
    /// Gets the notes (at most 2000 characters).
    /// </summary>
    public string? Notes { get; init; }

    /// <summary>
    /// Gets the confirmed lines; an order line that is not listed is confirmed as ordered.
    /// </summary>
    public IReadOnlyList<OrderConfirmationLineInput>? Lines { get; init; }
}
