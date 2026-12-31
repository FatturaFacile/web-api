// <copyright file="GovSegregatedDocuments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>The kinds of document whose preparer can be kept apart from the approver.</summary>
public static class GovSegregatedDocuments
{
    /// <summary>A payment.</summary>
    public const string Payment = "payment";

    /// <summary>A purchase order.</summary>
    public const string PurchaseOrder = "purchase_order";

    /// <summary>A journal entry.</summary>
    public const string Journal = "journal";

    /// <summary>A payroll run.</summary>
    public const string PayrollRun = "payroll_run";

    /// <summary>Gets every kind of document.</summary>
    public static IReadOnlyList<string> All { get; } = [Payment, PurchaseOrder, Journal, PayrollRun];
}
