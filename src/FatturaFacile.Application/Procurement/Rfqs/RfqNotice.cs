// <copyright file="RfqNotice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// A notice to one invited supplier. The plaintext portal token of an invitation travels only in this notice: it is never
/// stored (only its SHA-256 is) and a transport must never log it.
/// </summary>
public sealed record RfqNotice
{
    /// <summary>
    /// Gets the kind of notice.
    /// </summary>
    public required RfqNoticeKind Kind { get; init; }

    /// <summary>
    /// Gets the RFQ.
    /// </summary>
    public required Guid RfqId { get; init; }

    /// <summary>
    /// Gets the RFQ number.
    /// </summary>
    public required string RfqNumber { get; init; }

    /// <summary>
    /// Gets the RFQ title.
    /// </summary>
    public required string RfqTitle { get; init; }

    /// <summary>
    /// Gets the buying company name.
    /// </summary>
    public required string BuyerCompany { get; init; }

    /// <summary>
    /// Gets the recipient supplier.
    /// </summary>
    public required Guid SupplierId { get; init; }

    /// <summary>
    /// Gets the recipient supplier name.
    /// </summary>
    public required string SupplierName { get; init; }

    /// <summary>
    /// Gets the recipient address (the notice is skipped when the supplier has none).
    /// </summary>
    public string? Email { get; init; }

    /// <summary>
    /// Gets the language of the notice (it, en, de or fr).
    /// </summary>
    public string Locale { get; init; } = "en";

    /// <summary>
    /// Gets the plaintext portal token (invitations only).
    /// </summary>
    public string? Token { get; init; }

    /// <summary>
    /// Gets the submission deadline.
    /// </summary>
    public DateTime? Deadline { get; init; }

    /// <summary>
    /// Gets the cancellation reason.
    /// </summary>
    public string? Reason { get; init; }

    /// <summary>
    /// Gets a value indicating whether the award covers only part of the RFQ.
    /// </summary>
    public bool IsPartialAward { get; init; }

    /// <summary>
    /// Gets the numbers of the purchase orders generated for the supplier.
    /// </summary>
    public IReadOnlyList<string> PurchaseOrderNumbers { get; init; } = [];
}
