// <copyright file="BuyingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.Buying;

/// <summary>
/// Registration of the requisition and RFQ services (the MediatR handlers and the validators are discovered by assembly
/// scanning).
/// </summary>
public static class BuyingRegistration
{
    /// <summary>
    /// Registers the requisition and RFQ services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddBuying(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<RequisitionAccess>();
        _ = services.AddScoped<RequisitionLineWriter>();
        _ = services.AddScoped<RequisitionLogWriter>();
        _ = services.AddScoped<RequisitionAssembler>();
        _ = services.AddScoped<ProductCatalogItemResolver>();
        _ = services.AddScoped<RequisitionApprovalPlanner>();
        _ = services.AddScoped<RequisitionConversionPlanner>();
        _ = services.AddScoped<RequisitionOrderConverter>();
        _ = services.AddScoped<RequisitionRfqConverter>();
        _ = services.AddScoped<RfqSupplierInviter>();
        _ = services.AddScoped<RfqJournal>();
        services.TryAddScoped<ICatalogItemResolver, SupplierCatalogItemResolver>();
        _ = services.AddScoped<RequisitionBudgetAllocations>();
        _ = services.AddScoped<RequisitionBudgetConsumption>();
        services.TryAddScoped<IRequisitionBudgetGateway, RequisitionBudgetGateway>();
        _ = services.AddScoped<RequisitionOneClickTokens>();
        _ = services.AddScoped<RequisitionApprovalNotifier>();
        return services;
    }
}
