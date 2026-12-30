// <copyright file="KpiCatalogue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using V = FatturaFacile.Application.KpiDashboards.KpiVocabulary;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The indicators a widget can show.</summary>
public static class KpiCatalogue
{
    /// <summary>Gets every indicator in catalog order.</summary>
    public static IReadOnlyList<KpiDefinition> All { get; } =
    [
        new(KpiCodes.RevenueYtdVsBudget, V.Ceo, V.AreaTrend, IsMonetary: true, IsStock: false, KpiSources.JournalEntries),
        new(KpiCodes.Ebitda, V.Ceo, V.WaterfallChart, IsMonetary: true, IsStock: false, KpiSources.JournalEntries),
        new(KpiCodes.NetFinancialPosition, V.Ceo, V.MetricCard, IsMonetary: true, IsStock: true, KpiSources.JournalEntries),
        new(KpiCodes.OrderBacklog, V.Ceo, V.MetricCard, IsMonetary: true, IsStock: true, KpiSources.SalesOrders),
        new(KpiCodes.HeadcountFte, V.Ceo, V.MetricCard, IsMonetary: false, IsStock: false, KpiSources.Employees),
        new(KpiCodes.Dso, V.Cfo, V.Gauge, IsMonetary: false, IsStock: false, KpiSources.Invoices),
        new(KpiCodes.Dpo, V.Cfo, V.Gauge, IsMonetary: false, IsStock: false, KpiSources.PassiveInvoices),
        new(KpiCodes.NetWorkingCapital, V.Cfo, V.WaterfallChart, IsMonetary: true, IsStock: true, KpiSources.JournalEntries),
        new(KpiCodes.CashRunway, V.Cfo, V.MetricCard, IsMonetary: false, IsStock: true, KpiSources.JournalEntries),
        new(KpiCodes.ArApAging, V.Cfo, V.Heatmap, IsMonetary: true, IsStock: true, KpiSources.Invoices),
        new(KpiCodes.VatLiability, V.Cfo, V.MetricCard, IsMonetary: true, IsStock: true, KpiSources.Invoices),
        new(KpiCodes.WeightedPipeline, V.Sales, V.Funnel, IsMonetary: true, IsStock: false, KpiSources.Opportunities),
        new(KpiCodes.WinRate, V.Sales, V.Gauge, IsMonetary: false, IsStock: false, KpiSources.Opportunities),
        new(KpiCodes.GrossMargin, V.Sales, V.AreaTrend, IsMonetary: false, IsStock: false, KpiSources.JournalEntries),
        new(KpiCodes.TopCustomers, V.Sales, V.TopNTable, IsMonetary: true, IsStock: false, KpiSources.Invoices),
        new(KpiCodes.TopProducts, V.Sales, V.TopNTable, IsMonetary: true, IsStock: false, KpiSources.Invoices),
        new(KpiCodes.InventoryTurnover, V.Operations, V.MetricCard, IsMonetary: false, IsStock: false, KpiSources.JournalEntries),
        new(KpiCodes.Otif, V.Operations, V.Gauge, IsMonetary: false, IsStock: false, KpiSources.SalesOrders),
        new(KpiCodes.Oee, V.Operations, V.WaterfallChart, IsMonetary: false, IsStock: false, KpiSources.ProductionOrders),
        new(KpiCodes.ScrapRate, V.Operations, V.AreaTrend, IsMonetary: false, IsStock: false, KpiSources.ProductionOrders),
        new(KpiCodes.HeadcountTurnover, V.Hr, V.MetricCard, IsMonetary: false, IsStock: false, KpiSources.Employees),
        new(KpiCodes.Absenteeism, V.Hr, V.AreaTrend, IsMonetary: false, IsStock: false, KpiSources.LeaveRequests),
        new(KpiCodes.OvertimeTrend, V.Hr, V.AreaTrend, IsMonetary: false, IsStock: false, KpiSources.Timesheets),
        new(KpiCodes.BillableUtilization, V.Hr, V.Gauge, IsMonetary: false, IsStock: false, KpiSources.Timesheets),
    ];

    /// <summary>Finds an indicator.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The definition, or <see langword="null"/>.</returns>
    public static KpiDefinition? Find(string? code) => All.FirstOrDefault(k => string.Equals(k.Code, code, StringComparison.Ordinal));

    /// <summary>The indicators of a preconfigured cockpit; the HR cockpit also shows the headcount.</summary>
    /// <param name="role">The role.</param>
    /// <returns>The indicators.</returns>
    public static IReadOnlyList<KpiDefinition> OfRole(string role)
    {
        var own = All.Where(k => string.Equals(k.Role, role, StringComparison.Ordinal));
        return string.Equals(role, V.Hr, StringComparison.Ordinal) ? [Find(KpiCodes.HeadcountFte)!, .. own] : [.. own];
    }
}
