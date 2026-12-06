// <copyright file="PayableBatchCriteriaInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The body of a payment batch request as the client sent it (Laravel "PayablesBatchCriteriaRequest"): an absent field stays
/// absent, so the validators can tell a missing field from an empty one.
/// </summary>
public sealed record PayableBatchCriteriaInput
{
    /// <summary>
    /// Gets the cutoff date: the items due by then are proposed.
    /// </summary>
    public Optional<string?> CutoffDate { get; init; }

    /// <summary>
    /// Gets a value indicating whether the cash discount is taken when it is available.
    /// </summary>
    public Optional<bool?> PrioritizeSkonto { get; init; }

    /// <summary>
    /// Gets the currency; the default currency of the tenant when absent.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the supplier the batch is restricted to.
    /// </summary>
    public Optional<Guid?> SupplierId { get; init; }

    /// <summary>
    /// Gets the invoices ticked in the wizard (UUIDs as text, so a malformed one is reported by its position).
    /// </summary>
    public Optional<IReadOnlyList<string>?> ItemIds { get; init; }

    /// <summary>
    /// Gets the credit notes ticked in the wizard (UUIDs as text).
    /// </summary>
    public Optional<IReadOnlyList<string>?> SetOffIds { get; init; }
}
