// <copyright file="DebtCollectionRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.DebtCollection.Policies;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.DebtCollection;

/// <summary>Registers the services of the dunning and debt collection module.</summary>
public static class DebtCollectionRegistration
{
    /// <summary>Adds the dunning services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddDebtCollection(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<DefaultPolicyProvisioner>();
        _ = services.AddScoped<PolicyResolver>();
        _ = services.AddScoped<InterestRateResolver>();
        _ = services.AddScoped<DebtJurisdictionResolver>();
        _ = services.AddScoped<PolicyReader>();
        _ = services.AddScoped<PolicyWriter>();
        services.TryAddScoped<IPostedInterestSource, NoPostedInterest>();
        return services;
    }
}
