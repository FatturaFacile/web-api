// <copyright file="MasterDataRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.MasterData;

/// <summary>Registers master data management.</summary>
public static class MasterDataRegistration
{
    /// <summary>Adds the services; a host registers its own <see cref="IBusinessRegistrySearch"/> first.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddMasterData(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<IBusinessRegistrySearch, UnavailableBusinessRegistrySearch>();
        _ = services.AddSingleton<MdmBatchQueue>().AddScoped<PartnerDirectory>().AddScoped<PartnerRecords>().AddScoped<PartnerMerger>();
        return services;
    }
}
