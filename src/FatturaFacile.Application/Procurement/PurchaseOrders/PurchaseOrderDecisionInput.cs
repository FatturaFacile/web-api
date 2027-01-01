// <copyright file="PurchaseOrderDecisionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// The optional fields of an approve or reject request (Laravel "WorkflowActionRequest"). The reason, else the notes, is
/// the comment of a decision taken in the approval workflow; the manual decision ignores them.
/// </summary>
public sealed record PurchaseOrderDecisionInput
{
    /// <summary>
    /// Gets the reason of the decision (at most 1000 characters).
    /// </summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>
    /// Gets the notes of the decision (at most 2000 characters).
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Gets the user the decision is delegated to.
    /// </summary>
    public Optional<Guid?> DelegateToUserId { get; init; }
}
