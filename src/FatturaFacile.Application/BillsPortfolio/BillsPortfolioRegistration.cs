// <copyright file="BillsPortfolioRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.BillsPortfolio;

/// <summary>
/// Registers the services of the bills and checks portfolio.
/// </summary>
public static class BillsPortfolioRegistration
{
    /// <summary>Adds the portfolio services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddBillsPortfolio(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<StampRuleResolver>();
        _ = services.AddScoped<InstallmentPortfolio>();
        _ = services.AddScoped<PortfolioPayables>();
        _ = services.AddScoped<EffectCoverage>();
        _ = services.AddScoped<EffectRegistrationPoster>();
        _ = services.AddScoped<EffectReader>();
        _ = services.AddScoped<AccountDefaultReader>();
        return services;
    }
}
