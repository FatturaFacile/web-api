// <copyright file="ApprovalMatrixInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// The fields of an approval matrix in a creation request (Laravel "StoreProcurementApprovalMatrixRequest" and
/// "StoreInvoiceApprovalMatrixRequest").
/// </summary>
public sealed record ApprovalMatrixInput
{
    /// <summary>
    /// Gets the document the matrix governs, "purchase_order" or "purchase_requisition" (procurement matrices only).
    /// </summary>
    public Optional<string?> Target { get; init; }

    /// <summary>
    /// Gets the name of the matrix.
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the cost center the matrix is restricted to.
    /// </summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>
    /// Gets the levels of the matrix.
    /// </summary>
    public Optional<IReadOnlyList<ApprovalMatrixTierInput>?> Tiers { get; init; }
}
