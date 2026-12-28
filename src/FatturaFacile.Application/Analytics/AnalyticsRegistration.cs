// <copyright file="AnalyticsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Designer;
using FatturaFacile.Application.Analytics.Export;
using FatturaFacile.Application.Analytics.Schedules;
using FatturaFacile.Application.Analytics.Semantic;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Analytics;

/// <summary>Registers the analytics services.</summary>
public static class AnalyticsRegistration
{
    /// <summary>Adds the analytics services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddAnalytics(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services
            .AddScoped<KpiContext>()
            .AddScoped<IKpiCalculator, SalesKpiCalculator>()
            .AddScoped<IKpiCalculator, PurchasesKpiCalculator>()
            .AddScoped<IKpiCalculator, MarginKpiCalculator>()
            .AddScoped<IKpiCalculator, ReceivablesAgingKpiCalculator>()
            .AddScoped<IKpiCalculator, PayablesAgingKpiCalculator>()
            .AddScoped<IKpiCalculator, StockValueKpiCalculator>()
            .AddScoped<IKpiCalculator, ProjectMarginKpiCalculator>()
            .AddScoped<IKpiCalculator, HeadcountKpiCalculator>()
            .AddScoped<KpiCatalog>()
            .AddScoped<KpiReportService>()
            .AddScoped<IssuedInvoices>()
            .AddScoped<ReportDefinitionAccess>()
            .AddScoped<SemanticLoader>()
            .AddScoped<ISemanticSource, SalesDatasetSource>()
            .AddScoped<ISemanticSource, PurchasesDatasetSource>()
            .AddScoped<ISemanticSource, InventoryDatasetSource>()
            .AddScoped<ISemanticSource, LedgerDatasetSource>()
            .AddScoped<ISemanticSource, ProjectsDatasetSource>()
            .AddScoped<ISemanticSource, HeadcountDatasetSource>()
            .AddScoped<ISemanticSource, SalesLinesDatasetSource>()
            .AddScoped<ISemanticSource, PurchaseLinesDatasetSource>()
            .AddScoped<ISemanticSource, InventoryMovesDatasetSource>()
            .AddScoped<ISemanticSource, TimesheetsDatasetSource>()
            .AddScoped<SemanticCatalog>()
            .AddScoped<ReportEngine>()
            .AddScoped<ReportPlanner>()
            .AddScoped<DesignedReportAccess>()
            .AddScoped<PivotRunner>()
            .AddScoped<ReportExporter>()
            .AddScoped<ExportScheduleAccess>()
            .AddScoped<ExportScheduleMapper>()
            .AddScoped<ExportDownloadLinks>()
            .AddScoped<ExportRunRecorder>()
            .AddScoped<ScheduleExecutor>();
        return services;
    }
}
