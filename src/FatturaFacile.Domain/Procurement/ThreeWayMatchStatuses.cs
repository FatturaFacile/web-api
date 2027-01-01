// <copyright file="ThreeWayMatchStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The statuses of a three-way match log (Laravel "ThreeWayMatchingService").
/// </summary>
public static class ThreeWayMatchStatuses
{
    /// <summary>
    /// The invoice agrees with the goods received.
    /// </summary>
    public const string Matched = "matched";

    /// <summary>
    /// The invoice is above the value of the goods received.
    /// </summary>
    public const string PriceVariance = "price_variance";

    /// <summary>
    /// The invoices exceed the ordered value.
    /// </summary>
    public const string QuantityVariance = "quantity_variance";

    /// <summary>
    /// The variance was handed to a workflow.
    /// </summary>
    public const string EscalatedToWorkflow = "escalated_to_workflow";

    /// <summary>
    /// The variance was approved.
    /// </summary>
    public const string OverrideApproved = "override_approved";

    /// <summary>
    /// The variance was refused by its approvers.
    /// </summary>
    public const string Rejected = "rejected";

    /// <summary>
    /// Gets the statuses that leave the invoice payable.
    /// </summary>
    public static IReadOnlyList<string> Clearing { get; } = [Matched, OverrideApproved];

    /// <summary>
    /// Gets the statuses with a variance to approve.
    /// </summary>
    public static IReadOnlyList<string> Approvable { get; } = [PriceVariance, QuantityVariance, EscalatedToWorkflow];
}
