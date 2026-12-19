// <copyright file="ExpenseAllowanceMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>How a per-diem allowance is worked out.</summary>
public static class ExpenseAllowanceMethods
{
    /// <summary>A flat daily rate.</summary>
    public const string FlatRate = "flat_rate";

    /// <summary>A flat rate reduced when meals or lodging are reimbursed.</summary>
    public const string Mixed = "mixed";

    /// <summary>Analytic: the expenses are reimbursed on receipts and the allowance is the small daily sum.</summary>
    public const string Analytic = "analytic";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [FlatRate, Mixed, Analytic];
}
