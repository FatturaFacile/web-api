// <copyright file="BudgetApprovalActions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Budgeting;

/// <summary>The actions of the approval of a budget version.</summary>
public static class BudgetApprovalActions
{
    /// <summary>Sent to approval.</summary>
    public const string Submit = "submit";

    /// <summary>Approved.</summary>
    public const string Approve = "approve";

    /// <summary>Sent back to draft.</summary>
    public const string Reject = "reject";

    /// <summary>Locked.</summary>
    public const string Lock = "lock";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Submit, Approve, Reject, Lock];
}
