// <copyright file="RequisitionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Buying.Requisitions;

/// <summary>
/// The statuses of a purchase requisition (Laravel "RequisitionStatus" plus the "sourcing" and "ordered" states the RFQ flow
/// writes) and the rules that depend on them.
/// </summary>
public static class RequisitionStatuses
{
    /// <summary>The requisition is being written.</summary>
    public const string Draft = "draft";

    /// <summary>The budget check is running.</summary>
    public const string PendingBudgetCheck = "pending_budget_check";

    /// <summary>The submission was refused by a hard budget block.</summary>
    public const string BudgetExceededBlocked = "budget_exceeded_blocked";

    /// <summary>The requisition waits for an approver.</summary>
    public const string PendingApproval = "pending_approval";

    /// <summary>The requisition is approved.</summary>
    public const string Approved = "approved";

    /// <summary>The requisition was rejected.</summary>
    public const string Rejected = "rejected";

    /// <summary>An RFQ is collecting offers for it.</summary>
    public const string Sourcing = "sourcing";

    /// <summary>All its lines were ordered through an RFQ award.</summary>
    public const string Ordered = "ordered";

    /// <summary>Part of its lines was converted.</summary>
    public const string PartiallyConverted = "partially_converted";

    /// <summary>Every line was converted.</summary>
    public const string Converted = "converted";

    /// <summary>The requisition was cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>
    /// Determines whether the requisition fields can be edited; the legacy routes also reopen a rejected requisition.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <param name="legacy">Whether the legacy ("requisitions") rules apply.</param>
    /// <returns><see langword="true"/> when editable.</returns>
    public static bool IsEditable(string status, bool legacy) =>
        StatusMatch.In(status, Draft, BudgetExceededBlocked) || (legacy && StatusMatch.Is(status, Rejected));

    /// <summary>
    /// Determines whether the requisition can be submitted for approval.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <param name="legacy">Whether the legacy rules apply.</param>
    /// <returns><see langword="true"/> when submittable.</returns>
    public static bool IsSubmittable(string status, bool legacy) => IsEditable(status, legacy);

    /// <summary>
    /// Determines whether lines can be converted into an RFQ or an order.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when convertible.</returns>
    public static bool IsConvertible(string status) => StatusMatch.In(status, Approved, PartiallyConverted);

    /// <summary>
    /// Determines whether an RFQ can quote the lines of the requisition.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when quotable.</returns>
    public static bool IsQuotable(string status) => StatusMatch.In(status, Approved, Sourcing, PartiallyConverted);
}
