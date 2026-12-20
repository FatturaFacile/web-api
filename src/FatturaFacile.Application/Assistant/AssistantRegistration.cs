// <copyright file="AssistantRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Assistant.Catalogue;
using FatturaFacile.Application.Assistant.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.Assistant;

/// <summary>
/// Registers the services of the Assistant module.
/// </summary>
public static class AssistantRegistration
{
    /// <summary>
    /// Adds the Assistant services and closed query catalogue to the container.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddAssistant(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddOptions<AssistantOptions>();
        _ = services.AddScoped<ICatalogueQuery, OpenReceivablesQuery>();
        _ = services.AddScoped<ICatalogueQuery, OverdueReceivablesQuery>();
        _ = services.AddScoped<ICatalogueQuery, TopCustomersQuery>();
        _ = services.AddScoped<ICatalogueQuery, RevenueByMonthQuery>();
        _ = services.AddScoped<ICatalogueQuery, OpenPayablesQuery>();
        _ = services.AddScoped<ICatalogueQuery, InvoicesAwaitingApprovalQuery>();
        _ = services.AddScoped<ICatalogueQuery, CashPositionQuery>();
        _ = services.AddScoped<ICatalogueQuery, ExpiringContractsQuery>();
        _ = services.AddScoped<QueryCatalogue>();
        _ = services.AddScoped<KeywordIntentResolver>();
        _ = services.AddScoped<ModelIntentResolver>();
        _ = services.AddScoped<AssistantStore>();
        _ = services.AddScoped<AssistantService>();
        services.TryAddScoped<IAssistantReadOnlyRunner, DirectAssistantReadOnlyRunner>();
        return services;
    }
}
