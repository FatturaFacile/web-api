// <copyright file="PosOrderInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>A cart sent by a till, shared by checkout, parking and the offline batch.</summary>
public record PosOrderInput
{
    /// <summary>Gets the client key that makes the request idempotent.</summary>
    public Guid? ClientOfflineUuid { get; init; }

    /// <summary>Gets the shift.</summary>
    public Guid? PosSessionId { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the customer to create at the counter when no identifier is given.</summary>
    public CreateQuickPosCustomerCommand? NewCustomer { get; init; }

    /// <summary>Gets the price list chosen at the till.</summary>
    public Guid? PriceListId { get; init; }

    /// <summary>Gets the document asked for, "receipt" when omitted.</summary>
    public string? DocumentType { get; init; }

    /// <summary>Gets when the till made the sale.</summary>
    public DateTimeOffset? IssuedAt { get; init; }

    /// <summary>Gets the note.</summary>
    public string? Note { get; init; }

    /// <summary>Gets the table label.</summary>
    public string? TableLabel { get; init; }

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<PosOrderLineInput>? Lines { get; init; }

    /// <summary>Gets the split payments.</summary>
    public IReadOnlyList<PosPaymentInput>? Payments { get; init; }
}
