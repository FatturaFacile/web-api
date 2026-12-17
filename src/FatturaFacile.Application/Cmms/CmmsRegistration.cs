// <copyright file="CmmsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Assets;
using FatturaFacile.Application.Cmms.Meters;
using FatturaFacile.Application.Cmms.Plans;
using FatturaFacile.Application.Cmms.Reorders;
using FatturaFacile.Application.Cmms.Reports;
using FatturaFacile.Application.Cmms.SpareParts;
using FatturaFacile.Application.Cmms.WorkOrders;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Cmms;

/// <summary>Registers the services of the CMMS module.</summary>
public static class CmmsRegistration
{
    /// <summary>Adds the CMMS services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddCmms(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<CmmsAssetBook>();
        _ = services.AddScoped<CmmsAssetWriter>();
        _ = services.AddScoped<CmmsAssetSelection>();
        _ = services.AddScoped<CmmsHierarchyRules>();
        _ = services.AddScoped<CmmsMeterRecorder>();
        _ = services.AddScoped<CmmsTelemetryIngester>();
        _ = services.AddScoped<CmmsPlanBook>();
        _ = services.AddScoped<CmmsPlanWriter>();
        _ = services.AddScoped<CmmsPlanEvaluator>();
        _ = services.AddScoped<CmmsWorkOrderRaiser>();
        _ = services.AddScoped<CmmsWorkOrderBook>();
        _ = services.AddScoped<CmmsWorkOrderDesk>();
        _ = services.AddScoped<CmmsWorkOrderAssetSync>();
        _ = services.AddScoped<CmmsWorkOrderMover>();
        _ = services.AddScoped<CmmsWorkOrderWriter>();
        _ = services.AddScoped<CmmsWorkOrderSelection>();
        _ = services.AddScoped<CmmsSparePartBook>();
        _ = services.AddScoped<CmmsStockReader>();
        _ = services.AddScoped<CmmsReorderDesk>();
        _ = services.AddScoped<CmmsReportReader>();
        return services;
    }
}
