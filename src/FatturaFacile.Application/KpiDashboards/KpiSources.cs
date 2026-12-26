// <copyright file="KpiSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The document types behind the indicators.</summary>
public static class KpiSources
{
    /// <summary>Journal entries.</summary>
    public const string JournalEntries = "journal_entries";

    /// <summary>Sales invoices.</summary>
    public const string Invoices = "invoices";

    /// <summary>Supplier invoices.</summary>
    public const string PassiveInvoices = "passive_invoices";

    /// <summary>Sales orders.</summary>
    public const string SalesOrders = "sales_orders";

    /// <summary>Opportunities.</summary>
    public const string Opportunities = "opportunities";

    /// <summary>Employees.</summary>
    public const string Employees = "employees";

    /// <summary>Leave requests.</summary>
    public const string LeaveRequests = "leave_requests";

    /// <summary>Timesheets.</summary>
    public const string Timesheets = "timesheets";

    /// <summary>Production orders.</summary>
    public const string ProductionOrders = "production_orders";
}
