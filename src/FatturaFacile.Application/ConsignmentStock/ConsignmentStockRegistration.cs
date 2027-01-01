// <copyright file="ConsignmentStockRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Dependency injection registration for the consignment stock services.
/// </summary>
public static class ConsignmentStockRegistration
{
    /// <summary>Adds the consignment stock services to the container.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddConsignmentStock(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ConsignmentTexts>();
        _ = services.AddScoped<ConsignmentLedger>();
        _ = services.AddScoped<ConsignmentViews>();
        _ = services.AddScoped<ConsignmentRegisterWriter>();
        _ = services.AddScoped<ConsignmentStockMover>();
        _ = services.AddScoped<ConsignmentDocumentGenerator>();
        _ = services.AddScoped<ConsumptionPoster>();
        _ = services.AddScoped<ConsumptionPlanner>();
        _ = services.AddScoped<ConsignmentDispatcher>();
        _ = services.AddScoped<ConsignmentDeadlineNotifier>();
        _ = services.AddScoped<ConsignmentValuer>();
        return services;
    }
}
