// <copyright file="CustomerReturnLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// A line of the body of a customer return or of an eligibility check.
/// </summary>
public sealed record CustomerReturnLineInput
{
    /// <summary>Gets the invoice line the goods were sold with.</summary>
    public Optional<Guid?> InvoiceItemId { get; init; }

    /// <summary>Gets the delivery note line the goods were delivered with.</summary>
    public Optional<Guid?> DeliveryNoteItemId { get; init; }

    /// <summary>Gets the sales order line of the goods.</summary>
    public Optional<Guid?> SalesOrderItemId { get; init; }

    /// <summary>Gets the product.</summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>Gets the description (at most 255 characters).</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the quantity to return (required, above zero).</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the serial number.</summary>
    public Optional<string?> SerialNumber { get; init; }

    /// <summary>Gets the lot number.</summary>
    public Optional<string?> LotNumber { get; init; }

    /// <summary>Gets the reason code of the line (default the reason of the return).</summary>
    public Optional<string?> ReasonCode { get; init; }

    /// <summary>Gets the addresses of the photos.</summary>
    public Optional<IReadOnlyList<string>?> PhotoUrls { get; init; }

    /// <summary>
    /// Builds the line as the eligibility evaluator reads it.
    /// </summary>
    /// <returns>The line.</returns>
    public ReturnLineRequest ToRequest() =>
        new(InvoiceItemId.Value, DeliveryNoteItemId.Value, ProductId.Value, Quantity.Value ?? 0m, Description.Value);
}
