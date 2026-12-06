// <copyright file="RfqNoticeExtras.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The parts of a notice that depend on its kind.
/// </summary>
public sealed record RfqNoticeExtras
{
    /// <summary>
    /// Gets the plaintext portal token (invitations).
    /// </summary>
    public string? Token { get; init; }

    /// <summary>
    /// Gets the submission deadline (invitations and extensions).
    /// </summary>
    public DateTime? Deadline { get; init; }

    /// <summary>
    /// Gets the cancellation reason.
    /// </summary>
    public string? Reason { get; init; }

    /// <summary>
    /// Gets a value indicating whether the award is partial.
    /// </summary>
    public bool IsPartialAward { get; init; }

    /// <summary>
    /// Gets the numbers of the purchase orders generated for the supplier.
    /// </summary>
    public IReadOnlyList<string> PurchaseOrderNumbers { get; init; } = [];
}
