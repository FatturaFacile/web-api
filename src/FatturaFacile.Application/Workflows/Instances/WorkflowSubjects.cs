// <copyright file="WorkflowSubjects.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>The subject types of the application, with the modules whose read access lets a member put them under approval.</summary>
public static class WorkflowSubjects
{
    /// <summary>Gets every subject type, ordered by code; the first module is the one reported to clients.</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> Modules { get; } = new SortedDictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
    {
        ["dms_document"] = ["documents"],
        ["expense_report"] = ["expense_management"],
        ["inventory_adjustment"] = ["inventory"],
        ["leave_request"] = ["hr", "leave_management"],
        ["opportunity"] = ["crm"],
        ["passive_invoice"] = ["accounts_payable"],
        ["project"] = ["projects"],
        ["project_budget"] = ["projects"],
        ["project_change_order"] = ["projects"],
        ["project_cost_entry"] = ["projects"],
        ["purchase_order"] = ["procurement"],
        ["purchase_requisition"] = ["procurement"],
        ["sales_quote"] = ["invoicing"],
        ["three_way_match"] = ["procurement"],
    };
}
