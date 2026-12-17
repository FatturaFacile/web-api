// <copyright file="PrjCostVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>The values of budgets, costs and change orders.</summary>
public static class PrjCostVocabulary
{
    /// <summary>A budget not approved yet.</summary>
    public const string BudgetDraft = "draft";

    /// <summary>An approved budget or cost entry.</summary>
    public const string Approved = "approved";

    /// <summary>A rejected budget, cost entry or change order.</summary>
    public const string Rejected = "rejected";

    /// <summary>A cost entry waiting for approval.</summary>
    public const string Pending = "pending";

    /// <summary>A change order waiting for the decision.</summary>
    public const string Submitted = "submitted";

    /// <summary>A change order accepted and applied.</summary>
    public const string CustomerApproved = "customer_approved";

    /// <summary>The source type of an out-of-pocket expense.</summary>
    public const string ExpenseSource = "project_expense";

    /// <summary>The source type reserved for timesheets.</summary>
    public const string TimesheetSource = "Timesheet";

    /// <summary>Gets the categories of a cost entry.</summary>
    public static IReadOnlyList<string> CostCategories { get; } = ["labour", "material", "supplier", "fleet", "expense", "equipment"];

    /// <summary>Gets the categories of a budget.</summary>
    public static IReadOnlyList<string> BudgetCategories { get; } = ["labour", "material", "supplier", "fleet", "expense", "contingency"];

    /// <summary>Gets the categories of a change order line.</summary>
    public static IReadOnlyList<string> ChangeCategories { get; } = ["labour", "material", "supplier", "fleet", "expense", "equipment", "contingency"];

    /// <summary>Gets the kinds of out-of-pocket expense.</summary>
    public static IReadOnlyList<string> ExpenseTypes { get; } =
        ["travel_lodging", "meals_subsistence", "licensing_permits", "site_rentals", "laboratory_testing", "expense", "subcontractor", "equipment"];
}
