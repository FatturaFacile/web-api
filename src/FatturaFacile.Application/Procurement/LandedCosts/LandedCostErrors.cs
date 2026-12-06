// <copyright file="LandedCostErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// The errors of the landed costs: stable codes (translated under "problems.*") with their English messages.
/// </summary>
public static class LandedCostErrors
{
    /// <summary>
    /// The code of a landed cost that does not exist (or belongs to another tenant or company).
    /// </summary>
    public const string NotFound = "landed_cost_not_found";

    /// <summary>
    /// The code of a receipt or receipt line of an allocation that no longer exists.
    /// </summary>
    public const string ReceiptNotFound = "landed_cost_receipt_not_found";

    /// <summary>
    /// Builds the error of a landed cost that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException Missing() =>
        new(NotFound, "The landed cost does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a goods receipt (line) of an allocation that no longer exists.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException ReceiptMissing() =>
        new(ReceiptNotFound, "A goods receipt of the landed cost does not exist.", parameters: null);
}
