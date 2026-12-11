// <copyright file="RmaLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// A line of the body of a return authorisation: the line of the source document and the quantity to return.
/// </summary>
public sealed record RmaLineInput
{
    /// <summary>Gets the invoice line.</summary>
    public Optional<Guid?> InvoiceItemId { get; init; }

    /// <summary>Gets the sales order line.</summary>
    public Optional<Guid?> SalesOrderItemId { get; init; }

    /// <summary>Gets the quantity to return.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the serial number.</summary>
    public Optional<string?> SerialNumber { get; init; }

    /// <summary>Gets the lot number.</summary>
    public Optional<string?> LotNumber { get; init; }

    /// <summary>Gets the reason code of the line.</summary>
    public Optional<string?> ReasonCode { get; init; }

    /// <summary>
    /// Builds the line the preparation of a return reads.
    /// </summary>
    /// <returns>The line.</returns>
    public RmaDraftLine ToDraft() =>
        new(InvoiceItemId.Value, SalesOrderItemId.Value, Quantity.Value ?? 0m, SerialNumber.Value, LotNumber.Value, ReasonCode.Value);
}
