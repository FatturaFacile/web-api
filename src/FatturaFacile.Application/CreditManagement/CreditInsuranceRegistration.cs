// <copyright file="CreditInsuranceRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Insurance;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.CreditManagement;

/// <summary>Registers the services of the credit insurance.</summary>
public static class CreditInsuranceRegistration
{
    /// <summary>Adds the credit insurance services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddCreditInsurance(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<CreditInsuranceLedger>();
        _ = services.AddScoped<InsurancePresenter>();
        return services;
    }
}
