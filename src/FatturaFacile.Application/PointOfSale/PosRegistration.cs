// <copyright file="PosRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Registers the services of the point of sale.</summary>
public static class PosRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddPointOfSale(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services
            .AddScoped<PosPresenter>()
            .AddScoped<PosCashDrawer>()
            .AddScoped<PosCatalogBuilder>()
            .AddScoped<PosOrderPresenter>()
            .AddScoped<PosPriceBook>()
            .AddScoped<PosOrderBuilder>()
            .AddScoped<PosProblemText>()
            .AddScoped<PosTenderCheck>()
            .AddScoped<PosStockIssuer>()
            .AddScoped<PosInvoicing>()
            .AddScoped<PosCheckout>()
            .AddScoped<PosFigures>()
            .AddScoped<PosLedger>()
            .AddScoped<PosStockReturner>();
    }
}
