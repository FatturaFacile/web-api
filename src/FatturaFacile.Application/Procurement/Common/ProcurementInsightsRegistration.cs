// <copyright file="ProcurementInsightsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Analytics;
using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Application.Procurement.DocumentFlow;
using FatturaFacile.Application.Procurement.PriceChecks;
using FatturaFacile.Application.Procurement.Srm;
using FatturaFacile.Application.Procurement.Suggestions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.Procurement.Common;

/// <summary>
/// Registers the services of the procurement analytics, the document flow, the offers and price checks, the purchase suggestions
/// and the SRM dashboard.
/// </summary>
public static class ProcurementInsightsRegistration
{
    /// <summary>
    /// Registers the services. The purchase demand defaults to "nothing to buy" because the inventory and the manufacturing
    /// modules, which own the reorder rules and the MRP, are not ported yet.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddProcurementInsights(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ProcurementAnalyticsReader>();
        _ = services.AddScoped<DocumentFlowResolver>();
        _ = services.AddScoped<DocumentFlowGraphBuilder>();
        _ = services.AddScoped<DocumentFlowQuantityReader>();
        _ = services.AddScoped<SupplierOfferFinder>();
        _ = services.AddScoped<PurchasePriceChecker>();
        services.TryAddScoped<IPurchaseDemandSource, NoPurchaseDemandSource>();
        _ = services.AddScoped<PurchaseSuggestionGenerator>();
        _ = services.AddScoped<PurchaseSuggestionConverter>();
        _ = services.AddScoped<SupplierRanking>();
        _ = services.AddScoped<SrmPipelineReader>();
        _ = services.AddScoped<SrmComplianceReader>();
        _ = services.AddScoped<SrmDashboardBuilder>();
        return services;
    }
}
