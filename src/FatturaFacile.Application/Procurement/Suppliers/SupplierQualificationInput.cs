// <copyright file="SupplierQualificationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// The body of the qualification of a supplier as the client sent it (Laravel "UpdateSupplierQualificationRequest").
/// </summary>
public sealed record SupplierQualificationInput
{
    /// <summary>
    /// Gets the new qualification status.
    /// </summary>
    public Optional<string?> QualificationStatus { get; init; }

    /// <summary>
    /// Gets the day the qualification has to be reviewed ("yyyy-MM-dd").
    /// </summary>
    public Optional<string?> ReviewDate { get; init; }

    /// <summary>
    /// Gets the over-receipt tolerance of the supplier in percent.
    /// </summary>
    public Optional<decimal?> OverReceiptTolerancePercent { get; init; }

    /// <summary>
    /// Gets the invoice price tolerance of the supplier in percent.
    /// </summary>
    public Optional<decimal?> PriceTolerancePercent { get; init; }

    /// <summary>
    /// Gets the notes (kept for the audit trail of Laravel, which is not ported).
    /// </summary>
    public Optional<string?> Notes { get; init; }
}
