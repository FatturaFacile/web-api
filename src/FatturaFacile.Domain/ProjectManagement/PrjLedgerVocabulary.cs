// <copyright file="PrjLedgerVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>The values of the cost ledger, the earned value alerts and the control tower.</summary>
public static class PrjLedgerVocabulary
{
    /// <summary>Approved timesheets.</summary>
    public const string TimesheetLabor = "TimesheetLabor";

    /// <summary>Approved employee expenses.</summary>
    public const string EmployeeExpense = "EmployeeExpense";

    /// <summary>Vendor invoices and goods receipts.</summary>
    public const string VendorInvoice = "VendorInvoice";

    /// <summary>Warehouse material issues.</summary>
    public const string WarehouseMaterialIssue = "WarehouseMaterialIssue";

    /// <summary>Overhead pools of the cost centres allocated to the project.</summary>
    public const string OverheadAllocation = "OverheadAllocation";

    /// <summary>Open purchase orders: committed, not yet actual.</summary>
    public const string PurchaseCommitment = "PurchaseCommitment";

    /// <summary>A manual correction.</summary>
    public const string Adjustment = "Adjustment";

    /// <summary>Percentage of completion by cost to cost.</summary>
    public const string PocCostToCost = "poc_cost_to_cost";

    /// <summary>Completed contract.</summary>
    public const string CompletedContract = "completed_contract";

    /// <summary>Annual cost method of infrastructure works.</summary>
    public const string InfraAnnualCost = "infra_annual_cost";

    /// <summary>A derogation waiting for the decision.</summary>
    public const string DerogationPending = "pending";

    /// <summary>A derogation approved as an exception.</summary>
    public const string DerogationApproved = "approved_derogation";

    /// <summary>A derogation converted into a change order.</summary>
    public const string DerogationConverted = "converted_change_order";

    /// <summary>The overhead driver: approved hours of the period.</summary>
    public const string DriverLaborHours = "labor_hours";

    /// <summary>The overhead driver: approved direct cost of the period.</summary>
    public const string DriverDirectCost = "direct_cost";

    /// <summary>The overhead driver: weights sent by the caller.</summary>
    public const string DriverCustomWeights = "custom_weights";

    /// <summary>Gets the sources that make up the actual cost, in the order of the profitability waterfall.</summary>
    public static IReadOnlyList<string> ActualSources { get; } = [TimesheetLabor, EmployeeExpense, VendorInvoice, WarehouseMaterialIssue, OverheadAllocation, Adjustment];

    /// <summary>Gets the ledger sources fed by approved cost entries.</summary>
    public static IReadOnlyList<string> CostEntrySources { get; } = [TimesheetLabor, EmployeeExpense, VendorInvoice, WarehouseMaterialIssue];

    /// <summary>Gets the cost categories of the control tower.</summary>
    public static IReadOnlyList<string> TowerCategories { get; } = ["Materials", "ExternalServices", "InternalLabor", "Rentals", "Travel"];

    /// <summary>Gets the overhead drivers.</summary>
    public static IReadOnlyList<string> Drivers { get; } = [DriverLaborHours, DriverDirectCost, DriverCustomWeights];

    /// <summary>Gets the granularities of the portfolio S-curve.</summary>
    public static IReadOnlyList<string> Granularities { get; } = ["day", "week", "month"];

    /// <summary>Gets the statuses of purchase orders whose open value is still a commitment.</summary>
    public static IReadOnlyList<string> OpenOrderStatuses { get; } = ["approved", "sent", "confirmed", "partially_received"];

    /// <summary>Gives the ledger source of a cost entry, by its category.</summary>
    /// <param name="category">The cost category.</param>
    /// <returns>The ledger source.</returns>
    public static string SourceOfCategory(string category) => category switch
    {
        "labour" => TimesheetLabor,
        "expense" => EmployeeExpense,
        "material" => WarehouseMaterialIssue,
        _ => VendorInvoice,
    };
}
