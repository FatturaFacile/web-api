// <copyright file="CollectionRemittancesRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Application.CollectionRemittances.Mandates;
using FatturaFacile.Application.CollectionRemittances.Remittances;
using FatturaFacile.Application.CollectionRemittances.Unpaids;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.CollectionRemittances;

/// <summary>Registers the services of the collection remittances.</summary>
public static class CollectionRemittancesRegistration
{
    /// <summary>Adds the collection services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddCollectionRemittances(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<CollectionCompany>();
        _ = services.AddScoped<MandateStore>();
        _ = services.AddScoped<DebtorReader>();
        _ = services.AddScoped<RemittancePlanner>();
        _ = services.AddScoped<CreditLineDrawing>();
        _ = services.AddScoped<RemittanceLedger>();
        _ = services.AddScoped<RemittanceFileWriter>();
        _ = services.AddScoped<RemittancePresenter>();
        _ = services.AddScoped<RemittanceCreator>();
        _ = services.AddScoped<UnpaidPresenter>();
        _ = services.AddScoped<UnpaidRegistrar>();
        return services;
    }
}
