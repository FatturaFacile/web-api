// <copyright file="ReimbursementRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>The vocabulary of reimbursements.</summary>
public static class ReimbursementRules
{
    /// <summary>A journey with an own vehicle.</summary>
    public const string Mileage = "mileage";

    /// <summary>An expense.</summary>
    public const string Expense = "expense";

    /// <summary>Waiting for a decision.</summary>
    public const string Submitted = "submitted";

    /// <summary>Approved, waiting for the payment.</summary>
    public const string Approved = "approved";

    /// <summary>Rejected.</summary>
    public const string Rejected = "rejected";

    /// <summary>Paid and posted.</summary>
    public const string Paid = "paid";
}
