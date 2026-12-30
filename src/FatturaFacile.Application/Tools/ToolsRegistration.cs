// <copyright file="ToolsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Tools;

/// <summary>Registers the services of the "Tools" section.</summary>
public static class ToolsRegistration
{
    /// <summary>Adds the services of the "Tools" section.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddTools(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services
            .AddScoped<ToolDocuments>()
            .AddScoped<ToolTexts>()
            .AddScoped<NetSalary.NetSalaryTariffReader>();
    }
}
