// <copyright file="MobileWorkspaces.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// The role-adaptive workspaces of the mobile app (Laravel "mobile.workspace_roles" and "mobile.workspace_modules"). Owners and
/// administrators see all of them; the employee workspace (self service) is always available.
/// </summary>
public static class MobileWorkspaces
{
    /// <summary>The workspace of every employee.</summary>
    public const string Employee = "employee";

    /// <summary>The workspace of the managers, with the approval inbox.</summary>
    public const string Manager = "manager";

    /// <summary>Gets the roles that open each workspace besides the employee one, in the order of the workspaces.</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> Roles { get; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
    {
        ["executive"] = ["executive", "ceo", "cfo", "director"],
        [Manager] = [Manager, "hr", "approver", "team_leader"],
        ["warehouse"] = ["warehouse", "warehouse_operator", "magazziniere"],
        ["field_technician"] = ["technician", "field_technician", "tecnico"],
        ["sales_agent"] = ["sales", "sales_agent", "agent", "agente"],
    };

    /// <summary>Gets the modules of each workspace.</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> Modules { get; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
    {
        [Employee] = ["clock", "shifts", "leave", "expenses", "payslips", "italian_payroll_self"],
        [Manager] = ["approvals_inbox", "project_profitability", "project_billing"],
        ["warehouse"] = ["barcode_scanner", "inventory_counts", "pick_lists"],
        ["field_technician"] = ["work_orders", "service_reports", "appointments"],
        ["sales_agent"] = ["customer_360", "quotes", "appointments"],
        ["executive"] = ["kpi_dashboard", "executive_dss", "analytical_accounting", "project_profitability", "project_billing", "approvals_inbox", "copilot"],
    };

    /// <summary>Gets the locales the app is translated in.</summary>
    public static IReadOnlyList<string> SupportedLocales { get; } = ["it-CH", "de-CH", "fr-CH", "en", "it-IT"];
}
