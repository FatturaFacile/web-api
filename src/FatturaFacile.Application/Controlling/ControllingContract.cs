// <copyright file="ControllingContract.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling;

/// <summary>The closed lists of values of the controlling module (the constants of the Laravel models).</summary>
public static class ControllingContract
{
    /// <summary>The source of the postings the module writes by hand.</summary>
    public const string ManualSource = "manual_analytical";

    /// <summary>The source of the postings of an overhead allocation run.</summary>
    public const string AllocationSource = "overhead_allocation";

    /// <summary>The nature of a revenue posting.</summary>
    public const string RevenueNature = "revenue";

    /// <summary>The types of a cost center.</summary>
    public static readonly IReadOnlyList<string> CenterTypes = ["production", "commercial", "administrative", "auxiliary_service", "profit_center"];

    /// <summary>The statuses of a job.</summary>
    public static readonly IReadOnlyList<string> JobStatuses = ["planned", "in_progress", "completed", "closed"];

    /// <summary>The sources of an analytical posting.</summary>
    public static readonly IReadOnlyList<string> SourceTypes = ["sales_invoice", "credit_note", "purchase_invoice", "payroll", "timesheet", "inventory_issue", ManualSource, AllocationSource];

    /// <summary>The natures of an analytical posting.</summary>
    public static readonly IReadOnlyList<string> Natures = [RevenueNature, "direct_material", "direct_labor", "variable_overhead", "fixed_overhead", "opex"];

    /// <summary>The modes a financial snapshot can be created in.</summary>
    public static readonly IReadOnlyList<string> SnapshotModes = ["compute", "manual"];
}
