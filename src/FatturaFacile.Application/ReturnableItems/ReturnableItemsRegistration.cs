// <copyright file="ReturnableItemsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Dependency injection of the returnable transport items services.</summary>
public static class ReturnableItemsRegistration
{
    /// <summary>Adds the returnable transport items services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddReturnableItems(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<RtiViews>();
        _ = services.AddScoped<RtiTexts>();
        _ = services.AddScoped<RtiNumbers>();
        _ = services.AddScoped<RtiBalanceProjector>();
        _ = services.AddScoped<RtiDepositService>();
        _ = services.AddScoped<RtiSanitationService>();
        _ = services.AddScoped<RtiCustodyService>();
        _ = services.AddScoped<RtiBillingService>();
        _ = services.AddScoped<RtiStatementService>();
        _ = services.AddScoped<RtiPickupService>();
        return services;
    }
}
