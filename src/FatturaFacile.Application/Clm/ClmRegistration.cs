// <copyright file="ClmRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Clm.Contracts;
using FatturaFacile.Application.Clm.Links;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Clm;

/// <summary>
/// Registers the services of the contract lifecycle management module.
/// </summary>
public static class ClmRegistration
{
    /// <summary>Adds the CLM services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddClm(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ClmCatalogue>();
        _ = services.AddScoped<ClmContractNumbers>();
        _ = services.AddScoped<ClmPresenter>();
        _ = services.AddScoped<ClmVersionRecorder>();
        _ = services.AddScoped<ClmClauseWriter>();
        _ = services.AddScoped<ClmIndexationService>();
        _ = services.AddScoped<ClmConsumedValue>();
        _ = services.AddScoped<IClmLinkedRecordResolver, ClmLinkedRecordResolver>();
        return services;
    }
}
