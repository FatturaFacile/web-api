// <copyright file="WorkflowsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Workflows;

/// <summary>Registers the workflow services.</summary>
public static class WorkflowsRegistration
{
    /// <summary>Adds the workflow services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddWorkflows(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services
            .AddScoped<WorkflowDefinitionReader>()
            .AddScoped<WorkflowNodeWriter>()
            .AddScoped<WorkflowPublisher>();
        return services;
    }
}
