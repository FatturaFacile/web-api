// <copyright file="ReportsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Reports.Common;
using FatturaFacile.Application.Reports.DailySummary;
using FatturaFacile.Application.Reports.Links;
using FatturaFacile.Application.Reports.Tracking;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Reports;

/// <summary>
/// Registers the services of the scheduled ERP reports (the handlers and validators are discovered by assembly scanning).
/// </summary>
public static class ReportsRegistration
{
    /// <summary>
    /// Registers the report services. A feature module fills a section of the daily summary by registering an
    /// <see cref="IDailySummarySection"/>; the host binds <see cref="ReportLinkOptions"/> from the "Reports" section.
    /// </summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddReports(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddOptions<ReportLinkOptions>();
        _ = services.AddScoped<ReportAccess>();
        _ = services.AddScoped<ReportAuditWriter>();
        _ = services.AddScoped<ReportSettingsReader>();
        _ = services.AddScoped<ReportQueue>();
        _ = services.AddScoped<ReportTrackingScope>();
        _ = services.AddScoped<ReportLinkSigner>();
        _ = services.AddScoped<DailySummaryAggregator>();
        _ = services.AddScoped<DailySummaryRenderer>();
        return services;
    }
}
