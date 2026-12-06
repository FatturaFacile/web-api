// <copyright file="CreditManagementRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Registers the services of the credit management endpoints.
/// </summary>
public static class CreditManagementRegistration
{
    /// <summary>
    /// Registers the customer lookup, the credit limit service and the credit risk assessor.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddCreditManagement(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<CreditCustomerLookup>();
        _ = services.AddScoped<CreditLimitService>();
        _ = services.AddScoped<CreditRiskAssessor>();
        return services;
    }
}
