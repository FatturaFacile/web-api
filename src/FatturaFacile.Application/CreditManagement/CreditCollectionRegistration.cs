// <copyright file="CreditCollectionRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Cases;
using FatturaFacile.Application.CreditManagement.Collection;
using FatturaFacile.Application.CreditManagement.Disputes;
using FatturaFacile.Application.CreditManagement.Promises;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.CreditManagement;

/// <summary>Registers the services of the collection cases, the promises to pay and the disputes.</summary>
public static class CreditCollectionRegistration
{
    /// <summary>Adds the collection services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddCreditCollection(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<CollectionReceivables>();
        _ = services.AddScoped<CollectionCaseEngine>();
        _ = services.AddScoped<CollectorDirectory>();
        _ = services.AddScoped<CollectionCasePresenter>();
        _ = services.AddScoped<PromiseResolver>();
        _ = services.AddScoped<DisputePresenter>();
        return services;
    }
}
