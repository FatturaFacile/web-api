// <copyright file="LeaveRequestStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The states of a leave request.</summary>
public static class LeaveRequestStatuses
{
    /// <summary>Waiting for a decision; its hours are reserved.</summary>
    public const string Pending = "pending_approval";

    /// <summary>Approved; its hours are used.</summary>
    public const string Approved = "approved";

    /// <summary>Refused; its hours returned to the balance.</summary>
    public const string Rejected = "rejected";

    /// <summary>Withdrawn; its hours returned to the balance.</summary>
    public const string Cancelled = "cancelled";
}
