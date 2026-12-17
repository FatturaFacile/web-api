// <copyright file="BudgetSourceTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Budgeting;

/// <summary>Documents that commit the budget.</summary>
public static class BudgetSourceTypes
{
    /// <summary>Purchase requisition.</summary>
    public const string Requisition = "requisition";

    /// <summary>Purchase order.</summary>
    public const string PurchaseOrder = "purchase_order";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [Requisition, PurchaseOrder];
}
