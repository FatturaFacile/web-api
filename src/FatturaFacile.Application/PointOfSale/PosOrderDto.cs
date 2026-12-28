// <copyright file="PosOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>An order as returned by the API.</summary>
public sealed record PosOrderDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number, null while the cart is open.</summary>
    public string? OrderNumber { get; init; }

    /// <summary>Gets the client key.</summary>
    public Guid ClientOfflineUuid { get; init; }

    /// <summary>Gets the shift.</summary>
    public Guid PosSessionId { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the price list.</summary>
    public Guid? PriceListId { get; init; }

    /// <summary>Gets the net total.</summary>
    public decimal SubtotalNet { get; init; }

    /// <summary>Gets the VAT total.</summary>
    public decimal TotalVat { get; init; }

    /// <summary>Gets the gross total.</summary>
    public decimal TotalGross { get; init; }

    /// <summary>Gets the signed Swiss cash rounding.</summary>
    public decimal CashRoundingAdjustment { get; init; }

    /// <summary>Gets what the customer pays.</summary>
    public decimal PayableTotal { get; init; }

    /// <summary>Gets the change.</summary>
    public decimal ChangeGiven { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the document asked for.</summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the invoice.</summary>
    public Guid? LinkedInvoiceId { get; init; }

    /// <summary>Gets the commercial document.</summary>
    public Guid? CommercialDocumentId { get; init; }

    /// <summary>Gets when the sale was made.</summary>
    public DateTime? IssuedAt { get; init; }

    /// <summary>Gets the note.</summary>
    public string? Note { get; init; }

    /// <summary>Gets the table label.</summary>
    public string? TableLabel { get; init; }

    /// <summary>Gets a value indicating whether something needs a manager.</summary>
    public bool SyncConflict { get; init; }

    /// <summary>Gets the things to look at.</summary>
    public IReadOnlyList<PosConflictDto> ConflictDetails { get; init; } = [];

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<PosOrderLineDto> Lines { get; init; } = [];

    /// <summary>Gets the payments.</summary>
    public IReadOnlyList<PosPaymentDto> Payments { get; init; } = [];

    /// <summary>Gets the invoice issued for the order.</summary>
    public PosOrderInvoiceDto? Invoice { get; init; }
}
