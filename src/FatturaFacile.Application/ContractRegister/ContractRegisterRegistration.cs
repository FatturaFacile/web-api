// <copyright file="ContractRegisterRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.ContractRegister.Parties;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.ContractRegister;

/// <summary>
/// Registers the services of the contract register.
/// </summary>
public static class ContractRegisterRegistration
{
    /// <summary>Adds the contract register services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddContractRegister(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ContractRegisterBook>();
        _ = services.AddScoped<ContractTerminationAccess>();
        _ = services.AddScoped<ContractPartyNames>();
        _ = services.AddScoped<IContractDocumentLibrary, PendingContractDocumentLibrary>();
        return services;
    }
}
