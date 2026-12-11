// <copyright file="ContractAuthoringRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.ContractAuthoring.PublicSigning;
using FatturaFacile.Application.ContractAuthoring.Signatures;
using FatturaFacile.Application.ContractAuthoring.Templates;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.ContractAuthoring;

/// <summary>
/// Registers the services of the contract authoring tools.
/// </summary>
public static class ContractAuthoringRegistration
{
    /// <summary>Adds the contract authoring services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddContractAuthoring(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ContractAuthoringCatalogue>();
        _ = services.AddScoped<ContractVersionBook>();
        _ = services.AddScoped<ContractTemplateAssembler>();
        _ = services.AddScoped<ContractTemplateBook>();
        _ = services.AddScoped<ContractSignatureWorkflow>();
        _ = services.AddScoped<ContractSigningGate>();
        _ = services.AddScoped<ContractSigningViewer>();
        _ = services.AddScoped<IServiceContractLookup, PendingServiceContractLookup>();
        return services;
    }
}
