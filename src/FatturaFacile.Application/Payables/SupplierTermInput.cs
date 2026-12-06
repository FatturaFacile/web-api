// <copyright file="SupplierTermInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The body of the creation and of the update of a cash-discount agreement as the client sent it (Laravel
/// "SupplierTermRequest"): an absent field stays absent, so an update only changes the fields that were sent.
/// </summary>
public sealed record SupplierTermInput
{
    /// <summary>
    /// Gets the supplier (creation only).
    /// </summary>
    public Optional<Guid?> SupplierId { get; init; }

    /// <summary>
    /// Gets the text of the payment clause, read when the percentage and the days are not given.
    /// </summary>
    public Optional<string?> Clause { get; init; }

    /// <summary>
    /// Gets the discount percentage.
    /// </summary>
    public Optional<decimal?> SkontoPercentage { get; init; }

    /// <summary>
    /// Gets the days within which the discount applies.
    /// </summary>
    public Optional<int?> SkontoDays { get; init; }

    /// <summary>
    /// Gets the days of the net payment term.
    /// </summary>
    public Optional<int?> NetDays { get; init; }

    /// <summary>
    /// Gets the reference (a contract number).
    /// </summary>
    public Optional<string?> Reference { get; init; }

    /// <summary>
    /// Gets the first day the agreement applies.
    /// </summary>
    public Optional<string?> ValidFrom { get; init; }

    /// <summary>
    /// Gets the last day the agreement applies.
    /// </summary>
    public Optional<string?> ValidTo { get; init; }

    /// <summary>
    /// Gets a value indicating whether the agreement is active.
    /// </summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public Optional<string?> Notes { get; init; }
}
