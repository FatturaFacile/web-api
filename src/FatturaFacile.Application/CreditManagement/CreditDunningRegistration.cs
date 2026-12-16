// <copyright file="CreditDunningRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Dunning;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.CreditManagement;

/// <summary>Registers the services of the dunning strategies.</summary>
public static class CreditDunningRegistration
{
    /// <summary>Adds the dunning strategy services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddCreditDunning(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<DunningStrategyPresenter>();
        _ = services.AddScoped<DunningDefaultKeeper>();
        _ = services.AddScoped<IDunningStrategyUsage, DunningStrategyUsageReader>();
        return services;
    }
}
