// <copyright file="BillingPlanStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The statuses of a billing plan ("billing_schedules.status") and of its items ("billing_schedule_items.status").
/// </summary>
public static class BillingPlanStatuses
{
    /// <summary>
    /// The plan has items to invoice.
    /// </summary>
    public const string Active = "active";

    /// <summary>
    /// Every item of the plan was invoiced.
    /// </summary>
    public const string Completed = "completed";

    /// <summary>
    /// The plan was cancelled.
    /// </summary>
    public const string Cancelled = "cancelled";

    /// <summary>
    /// The item waits for its target date and its invoice.
    /// </summary>
    public const string ItemPending = "pending";

    /// <summary>
    /// The item was invoiced.
    /// </summary>
    public const string ItemInvoiced = "invoiced";

    /// <summary>
    /// The item was cancelled with its plan.
    /// </summary>
    public const string ItemCancelled = "cancelled";

    /// <summary>
    /// The type of a plan billed by milestones.
    /// </summary>
    public const string MilestoneType = "milestone";

    /// <summary>
    /// Gets the statuses a plan list can be filtered by.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Active, Completed, Cancelled];
}
